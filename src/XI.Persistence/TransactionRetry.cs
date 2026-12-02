using System;
using System.Threading;
using MySqlConnector;

namespace XI.Persistence
{
    // A transaction run again when the server rolled it back on a lock conflict: a deadlock (1213, ER_LOCK_DEADLOCK) or a
    // lock wait timeout (1205, ER_LOCK_WAIT_TIMEOUT). Both are transient in MySqlConnector, so MySqlDatabase.Execute lets
    // them through to the transaction function, which IDatabase.Transaction turns into a rollback and false. Only for a
    // function that can run twice: its statements are rolled back between attempts, so it must change nothing outside
    // the database that a second run would repeat or skip (a packet sent, an in-memory state applied, an item moved).
    // Inside another transaction nothing is retried (the outer one owns the rollback; the conflict propagates to it).
    // Each attempt runs at READ COMMITTED (IDatabase.TransactionReadCommitted): every caller replaces one char's rows, a
    // DELETE then the INSERTs, and under REPEATABLE READ the DELETEs' gap locks deadlocked chars with adjacent ids so
    // often that six writing at once lost about one write in 25 after all four attempts (XI.Verify.QuestState.Live's
    // six-at-once check, 2026-12-02: 7 of 180 lost, all 1213 on the fourth attempt; at READ COMMITTED 0 retries).
    // READ COMMITTED takes far fewer gap locks, not none (an INSERT's unique-key check on a delete-marked row can still
    // lock a gap), so the retry stays as the backstop. Needs binlog off, ROW or MIXED (STATEMENT refuses it)
    public static class TransactionRetry
    {
        // attempts in all, the first included
        public const int MaxAttempts = 4;

        // the conflict that rolled the transaction back, if it was one: 1213 or 1205 anywhere in the exception's chain
        public static MySqlException LockConflict(Exception e)
        {
            for (; e != null; e = e.InnerException)
                if (e is MySqlException m && (m.ErrorCode == MySqlErrorCode.LockDeadlock || m.ErrorCode == MySqlErrorCode.LockWaitTimeout))
                    return m;
            return null;
        }

        // db.TransactionReadCommitted(fn), run again after a short random wait (5-10, 10-20, 20-40 ms) while it was rolled back on a
        // deadlock, MaxAttempts in all; retried(attempt, MySQL error number) before each new attempt. false: the last attempt
        // failed, or an attempt failed on something else, a lock wait timeout included (not retried)
        public static bool TransactionRetrying(this IDatabase db, Fn fn, Action<int, int> retried = null) =>
            TransactionRetrying(db, fn, retried, out _);

        // the same, and when it returns false, why the last attempt failed (Describe): IDatabase.Transaction rolls back on
        // any throw and returns false without logging it, so the caller's failure line is the only place the cause shows
        public static bool TransactionRetrying(this IDatabase db, Fn fn, Action<int, int> retried, out string failure)
        {
            for (int attempt = 1; ; attempt++)
            {
                MySqlException conflict = null;
                Exception thrown = null;
                bool ok = db.TransactionReadCommitted(() =>
                {
                    conflict = null;
                    thrown = null;
                    try
                    {
                        fn();
                    }
                    catch (Exception e)
                    {
                        thrown = e;
                        conflict = LockConflict(e);
                        throw;
                    }
                });
                // a lock wait timeout is not retried: it arrives only after innodb_lock_wait_timeout (50 s by default), and
                // these writes run in the zone tick, so a retry would stall the zone for that long again
                if (ok || conflict == null || conflict.ErrorCode == MySqlErrorCode.LockWaitTimeout || attempt >= MaxAttempts)
                {
                    failure = ok ? null : Describe(thrown, attempt);
                    return ok;
                }
                retried?.Invoke(attempt + 1, (int)conflict.ErrorCode);
                int unit = 5 << (attempt - 1);
                Thread.Sleep(unit + Random.Shared.Next(unit + 1));
            }
        }

        // a failed TransactionRetrying's cause, for a log line: "MySQL <number> <message>" for the first MySQL error in the
        // exception's chain, else "<exception type>: <message>"; "no exception" when the transaction failed without one
        // reaching the function (START TRANSACTION refused, a lost connection, the commit); ", attempt <n>" past the first
        public static string Describe(Exception thrown, int attempt)
        {
            MySqlException mysql = null;
            for (var e = thrown; e != null && mysql == null; e = e.InnerException) mysql = e as MySqlException;
            string cause = mysql != null ? $"MySQL {mysql.Number} {mysql.Message}"
                         : thrown != null ? $"{thrown.GetType().Name}: {thrown.Message}"
                         : "no exception (the transaction could not start or commit)";
            return attempt > 1 ? $"{cause}, attempt {attempt}" : cause;
        }
    }
}
