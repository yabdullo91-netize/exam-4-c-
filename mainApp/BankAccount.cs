using System;

namespace mainApp;

public class BankAccount
{
    public int AccountNumber { get; set; }
    public decimal Balance { get; set; }
    public AccountType Type { get; set; }

    public void Withdraw(decimal amount)
    {
        try
        {
            if (amount > Balance)
            {
                System.Console.WriteLine("mablag kofi nest");
                return;
            }
            else
            {
                Balance -= amount;
                System.Console.WriteLine("guzasht");
            }
        }
        catch (System.Exception)
        {
            System.Console.WriteLine("ощибка");
            throw;
        }
    }
}
