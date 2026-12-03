namespace ATM_Machine;

public delegate void WithdrawalHandler(string message);

internal class ATMService
{
    private BankAccount account;

    public event WithdrawalHandler WithdrawalSuccessful;
    public event WithdrawalHandler WithdrawalFailed;

    public ATMService(BankAccount account)
    {
        this.account = account;
    }

    public string Withdraw(decimal amount)
    {
        if (account.Withdraw(amount))
        {
            string message = $"{amount} withdrawn successfully.";

            if (WithdrawalSuccessful != null)
            {
                WithdrawalSuccessful(message);
            }

            return message;
        }
        else
        {
            string message = "Withdrawal failed. Insufficient balance.";

            if (WithdrawalFailed != null)
            {
                WithdrawalFailed(message);
            }

            return message;
        }
    }

}
