using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

// mutant-speed-3 (design.md section 4): the schema step's static variants of a bare array initializer (`static
// readonly int[] F = { ... }`, ThePurgation.cs's: before, `__i<n>_F() => { ... }` did not print, CS1525) and of a
// bare tuple array (`= { (..), (..) }`), each read in a foreach, and a statement switch inside a foreach's body: each a schema, each proven, and the written schema
// compiled and run under each switch
internal static partial class Program
{
    private static void SelfTestSchemaBare()
    {
        string root = Path.Combine(Path.GetTempPath(), $"questgolden-schemabare-{Environment.ProcessId}");
        string qc = Path.Combine(root, "src", "XI.QuestContent");
        Directory.CreateDirectory(qc);
        try
        {
            const string source = @"namespace XI.QuestContent.SchemaBare
{
    public sealed class P
    {
        // a bare array initializer, as ThePurgation's PurgationKeyItems
        static readonly int[] Keys =
        {
            1,
            2,
            3,
        };
        static readonly (int, int)[] Pairs = { (1, 2), (3, 4) };
        public static int Sum()
        {
            int s = 0;
            foreach (int k in Keys)
            {
                s += k;
            }
            foreach (var (a, b) in Pairs) s += a * b;
            return s;
        }
    }
}
";
            File.WriteAllText(Path.Combine(qc, "P.cs"), source);
            const string p = "src/XI.QuestContent/P.cs";
            var inputs = new List<MutantSchema.Input>
            {
                new() { Id = "K1", N = 1, Path = p, Old = "            2,\n", New = "" },
                new() { Id = "K2", N = 2, Path = p, Old = "            3,\n", New = "            4,\n" },
                new() { Id = "P1", N = 3, Path = p, Old = "(3, 4)", New = "(3, 5)" },
                new() { Id = "F1", N = 4, Path = p, Old = "                s += k;\n", New = "" },
                new() { Id = "F2", N = 5, Path = p, Old = "s += a * b;", New = "s += a + b;" },
                // a mutant that writes the `new` form itself: its proof would not hold (the fold takes it back to
                // the bare form), so it falls back, never a wrong schema
                new() { Id = "N1", N = 6, Path = p, Old = "= { (1, 2), (3, 4) };",
                        New = "= new (int, int)[] { (1, 2), (3, 4) };" },
            };
            var results = MutantSchema.Generate(root, inputs, MutantSchema.References(), out var files, _ => { });
            // K2: a 3-int array the compiler emits as a data blob (<PrivateImplementationDetails>): its new arm's blob
            // is a new compiler member, so it falls back for its constant data (sound), not for the printing
            // (CS1525 `{` before this fix, ThePurgation's 26)
            Check("  schema: a bare array initializer's static variant (a row dropped), a bare tuple array's, a " +
                  "statement in a foreach's body and an expression there are schemas; a row changed in a 3-int blob " +
                  "falls back for its constant data; a mutant writing the `new` form of a bare initializer falls back",
                  "K1 static-variant|K2 fallback constant data|P1 static-variant|F1 statement|F2 expression|N1 fallback",
                  string.Join("|", results.Select(r => $"{r.Id} " + (r.Status == "schema" ? r.Kind
                      : r.Id == "K2" && r.Reason.Contains("constant data") ? "fallback constant data" : r.Status))));
            if (files.Count != 1) return;
            var gen = CSharpSyntaxTree.ParseText(files.Single().Text, MutantSchema.Parse).GetRoot();
            var bad = new List<string>();
            if (!MutantSchema.Same(MutantSchema.Project(gen, 0), CSharpSyntaxTree.ParseText(source).GetRoot()))
                bad.Add("none");
            foreach (var (r, m) in results.Zip(inputs).Where(x => x.First.Status == "schema"))
            {
                int at = source.IndexOf(m.Old, StringComparison.Ordinal);
                string patched = source.Substring(0, at) + m.New + source.Substring(at + m.Old.Length);
                if (!MutantSchema.Same(MutantSchema.Project(gen, m.N),
                                       CSharpSyntaxTree.ParseText(patched, MutantSchema.Parse).GetRoot()))
                    bad.Add(m.Id);
            }
            Check("  schema: the bare initializers' schema specialised for each mutant is its patched file, for none " +
                  "the source; its makers return `new <type> { ... }`",
                  "|True", string.Join(",", bad) + "|" +
                  (files.Single().Text.Contains("new int[]") && files.Single().Text.Contains("new (int, int)[]")));

            // compiled and run: Sum() under no switch and under each (the variants made as the mutants mode makes
            // them: each block clears the caches and makes its own under its switch)
            var comp = CSharpCompilation.Create("SchemaBareSelfTest",
                new[] { CSharpSyntaxTree.ParseText(files.Single().Text, MutantSchema.Parse) },
                MutantSchema.References(), new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            using var pe = new MemoryStream();
            var emit = comp.Emit(pe);
            if (!emit.Success)
            {
                Fail("  schema: the bare initializers' schema compiles",
                     emit.Diagnostics.First(d => d.Severity == DiagnosticSeverity.Error).ToString());
                return;
            }
            pe.Position = 0;
            var alc = new AssemblyLoadContext("schemabare-selftest", isCollectible: true);
            var was = AppContext.GetData(MutantSchema.SwitchKey);
            var sw = new MutantSwitch();
            AppContext.SetData(MutantSchema.SwitchKey, sw);
            try
            {
                var asm = alc.LoadFromStream(pe);
                var variants = new SchemaVariants(asm);
                var sum = asm.GetType("XI.QuestContent.SchemaBare.P").GetMethod("Sum");
                string Run(int n)
                {
                    variants.Clear();
                    sw.Now = n.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    try
                    {
                        if (n != 0 && variants.Make(n) is { } threw) return "threw " + threw;
                        return sum.Invoke(null, null).ToString();
                    }
                    finally
                    {
                        sw.Now = "0";
                    }
                }
                Check("  schema: the bare initializers' schema run: none 20; K1 (2 dropped) 18, P1 ((3, 4) to (3, 5)) " +
                      "23, F1 (the foreach's sum dropped) 14, F2 (a * b to a + b) 16",
                      "20 18 23 14 16", string.Join(" ", new[] { 0, 1, 3, 4, 5 }.Select(Run)));
            }
            finally
            {
                AppContext.SetData(MutantSchema.SwitchKey, was);
                alc.Unload();
            }
        }
        finally
        {
            try { Directory.Delete(root, true); } catch (IOException) { }
        }
    }
}
