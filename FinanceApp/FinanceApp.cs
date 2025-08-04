using System;
using System.Collections.Generic;

public class FinanceApp
{
    private List<Transaction> _transactions = new();

    public void Run()
    {
        var account = new SavingsAccount("EcoBank458412m2025", 15000m);

        var t1 = new Transaction(1, DateTime.Now, 5000m, "School Fees");
        var t2 = new Transaction(2, DateTime.Now, 7000m, "Real Estate");
        var t3 = new Transaction(3, DateTime.Now, 1500m, "Laptop Purchase");

        var mobileMoney = new MobileMoneyProcessor();
        var bankTransfer = new BankTransferProcessor();
        var cryptoWallet = new CryptoWalletProcessor();

        Console.WriteLine("\n--- Processing Transactions ---\n");

        mobileMoney.Process(t1);
        account.ApplyTransaction(t1);

        bankTransfer.Process(t2);
        account.ApplyTransaction(t2);

        cryptoWallet.Process(t3);
        account.ApplyTransaction(t3);

        _transactions.Add(t1);
        _transactions.Add(t2);
        _transactions.Add(t3);

        Console.WriteLine("\nAll transactions completed.");
    }
}
