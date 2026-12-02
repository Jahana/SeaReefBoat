using System.Collections.Generic;

namespace XI.Persistence
{
    // Mirror of the db::Database virtual surface (src/common/database/database.h) that the
    // port actually needs. Return type is the public 0-indexed ResultSet façade; a null
    // result means the query was Invalid (the engine returns nullptr there).
    public interface IDatabase
    {
        ResultSet Execute(string query, IReadOnlyList<BoundValue> parameters);
        ResultSet ExecuteBulk(string query, IReadOnlyList<BoundValue> parameters);
        string Schema { get; }
        string Version { get; }
        string DriverVersion { get; }
        bool Transaction(Fn transactionFn);

        // Transaction at READ COMMITTED, for a write that replaces a char's rows (a DELETE, then the INSERTs): REPEATABLE
        // READ gap-locks the DELETE of rows that are not there, and chars with adjacent ids writing at once then deadlock
        // on each other's gaps (TransactionRetry). READ COMMITTED takes no gap lock for that DELETE (an INSERT's unique-key
        // check can still take one, so far fewer conflicts, not none). Joining an open transaction it
        // runs at that one's level. A database without isolation levels (the test fakes) runs Transaction
        bool TransactionReadCommitted(Fn transactionFn) => Transaction(transactionFn);
    }

    public delegate void Fn();
}
