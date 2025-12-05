namespace Services;

using System.Collections.Generic;
using Entities;

public static class TransactionLog
{
    private static readonly List<Transaction> _transactions = new List<Transaction>();

    public static void Record(Transaction tx)
    {
        if (tx == null) return;
        _transactions.Add(tx);
    }

    public static IReadOnlyList<Transaction> All() => _transactions.AsReadOnly();

    public static void Clear() => _transactions.Clear();
}
