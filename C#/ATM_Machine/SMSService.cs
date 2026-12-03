namespace ATM_Machine;

internal class SMSService : IWithdrawalNotification
{
    public void Notify(string message)
    {
        Console.WriteLine("SMS sent: " + message);
    }
}
