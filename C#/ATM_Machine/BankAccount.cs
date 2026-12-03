namespace ATM_Machine;

internal class BankAccount
{
    public decimal Balance { get; private set; } = 10000;

    public bool Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance -= amount;
            return true;
        }

        return false;
    }
}
