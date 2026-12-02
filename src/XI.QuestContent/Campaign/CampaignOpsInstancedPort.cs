// Quest rework C5 CO7 (campaign-ops-instanced): the Allied Ensign that sends a char who has accepted an instanced
// campaign op into its instanced battlefield (Everbloom Hollow). A LuaGlobalPort over the CO5 engine and the live
// ICampaignOpsHost, a sibling of CampaignOpsPort (CO6).
//
// Flow (C5-capture-co7): the ops NPC (Rasdinice, CampaignOpsPort) offers and accepts the instanced op exactly as it
// accepts a supply op -- the credit spend, the current op and the accepted step are its doing. The char then talks to
// the Allied Ensign (cs 200). While the op is accepted, the Ensign offers to send the char in (num0 = the op id); its
// finish hands the instance id back to the thin Lua stub, which calls player:createInstance(id) -- the engine's request
// queue (decision D6: lookup-free, the ambuscade pattern), NOT xi.instance.lookup. The run's own script (BraveDawnI /
// PitSpiderI) marks the op supplied on completion, so the ops NPC report records the clear.
//
// Entry gating lives here, not in the InstanceScript: createInstance (ZoneHost.Instances) queues the id and never runs
// registryRequirements / entryRequirements (those belong to the xi.instance trigger path this flow bypasses). So the
// Ensign is the gate -- it hands back an id only for a char whose own current op is an accepted, live instanced op of
// this nation, and only for a party of at most six. A helper without the op (current op 0) and an over-size party are
// refused here, returning nil so the stub creates nothing.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Campaign
{
    public sealed class CampaignOpsInstancedPort : LuaGlobalPort
    {
        public const string Key = "campaignopsinstanced";
        public const string File = "scripts/globals/campaignopsinstanced.lua";

        // the Allied Ensign event (C5-capture-co7: the in-field ensign plays cs 200, num0 = the op id). The idle talk
        // (no accepted instanced op) is the same event with no numbers.
        private const int EnsignEvent = 200;
        // the instanced run takes one full party (design: a single alliance of up to six). A larger party is refused,
        // as retail refuses forming the run over the cap [A -- the exact message is not captured].
        private const int MaxPartySize = 6;

        public override string CoverageKey => Key;
        public override string LuaFile => File;

        // the enlisted ops zones and the nation each serves (the same placement as the ops NPC; CO7 ships San d'Oria
        // live -- both must-do ops are San d'Oria). (B) Bastok and the Windurst instanced ops are booked carries.
        private static readonly IReadOnlyDictionary<ushort, CampaignNation> Zones = new Dictionary<ushort, CampaignNation>
        {
            [QuestContent.Zone.SouthernSanDoriaS] = CampaignNation.SanDoria,
            [QuestContent.Zone.WindurstWatersS]   = CampaignNation.Windurst,
        };

        // arm labels in the canonical K1 port-label form (trigger:<arm> for an onTrigger arm, finish:<arm> for an
        // onEventFinish arm), so the coverage gate can waive one that no flow reaches -- finish:party_too_big is
        // structurally unreachable (the golden harness forms a party of at most Flow.MaxChars = 6, never over the
        // MaxPartySize cap), so it carries a waiver in the #edges flow and is pinned by the VQ C5CO7 CO7Ensign check.
        public const string
            EnsignOffer = "trigger:offer",
            EnsignIdle = "trigger:idle",
            EnsignWrongNation = "trigger:wrong_nation",
            EnsignEnter = "finish:enter",
            EnsignFinishNoOp = "finish:no_op",
            EnsignFinishPartyTooBig = "finish:party_too_big",
            EnsignFinishNone = "finish:none";

        public override IReadOnlyList<LuaGlobalFunction> Functions { get; } = new[]
        {
            new LuaGlobalFunction("xi.campaignopsinstanced.ensignOnTrigger", LuaGlobalShape.PlayerNpc, EnsignOnTrigger),
            new LuaGlobalFunction("xi.campaignopsinstanced.ensignOnEventFinish", LuaGlobalShape.PlayerCsidOptionNpc, EnsignOnEventFinish),
        };

        public override IReadOnlyList<string> ArmLabels { get; } = new[]
        {
            EnsignOffer, EnsignIdle, EnsignWrongNation, EnsignEnter, EnsignFinishNoOp, EnsignFinishPartyTooBig, EnsignFinishNone,
        };

        // ---- helpers ----------------------------------------------------------------------------------------------

        static ICampaignOpsHost Host(ILuaGlobalCall c) => c.Facet<ICampaignOpsHost>();
        static int Step(IQuestContext q) => q.Player.CharVar(CampaignOpsPort.StepVar);

        // the char's current op, if it is a live instanced op of this nation that the char has accepted (and not yet
        // run). The one gate the Ensign applies beyond this is the party cap. Null for every other state.
        static CampaignOp AcceptedInstancedOp(ILuaGlobalCall c, CampaignNation nation)
        {
            int current = Host(c).CurrentOp;
            var op = current != 0 ? CampaignOpTable.ById(current) : null;
            if (op == null || op.Nation != nation || !CampaignOpTable.OfferableInstanced(op)) return null;
            return Step(c.Q) == CampaignOpsPort.StepAccepted ? op : null;
        }

        // ---- Allied Ensign ----------------------------------------------------------------------------------------

        public static object EnsignOnTrigger(ILuaGlobalCall c)
        {
            var q = c.Q;
            if (!Zones.TryGetValue(q.Zone, out var nation) || q.Player.CampaignAllegiance != (int)nation)
            {
                c.Reached(EnsignWrongNation);
                q.Player.StartEvent(EnsignEvent); // idle talk to a char of the wrong allegiance
                return null;
            }

            var op = AcceptedInstancedOp(c, nation);
            if (op != null)
            {
                // the Ensign offers to send the char in (cs 200, num0 = the op id)
                c.Reached(EnsignOffer);
                q.Player.StartEvent(EnsignEvent, op.Id);
            }
            else
            {
                // no accepted instanced op: the Ensign only talks
                c.Reached(EnsignIdle);
                q.Player.StartEvent(EnsignEvent);
            }
            return null;
        }

        // returns the instance_list id for the thin Lua stub to createInstance, or null to create nothing (a refusal)
        public static object EnsignOnEventFinish(ILuaGlobalCall c)
        {
            var q = c.Q;
            uint option = unchecked((uint)q.Option);
            if (!Zones.TryGetValue(q.Zone, out var nation) || q.Csid != EnsignEvent ||
                option == CampaignOpsPort.EventCancelledOption)
            {
                c.Reached(EnsignFinishNone);
                return null;
            }

            var op = AcceptedInstancedOp(c, nation);
            if (op == null)
            {
                // no accepted instanced op of this nation (a helper whose own current op is 0 lands here too)
                c.Reached(EnsignFinishNoOp);
                return null;
            }
            if (q.Player.PartySize > MaxPartySize)
            {
                c.Reached(EnsignFinishPartyTooBig);
                return null;
            }

            // enter: hand the run's id to the stub (player:createInstance(id), the request queue). The run's script
            // places the char and, on completion, marks the op supplied so the ops NPC report records the clear.
            c.Reached(EnsignEnter);
            return op.InstanceId;
        }
    }
}
