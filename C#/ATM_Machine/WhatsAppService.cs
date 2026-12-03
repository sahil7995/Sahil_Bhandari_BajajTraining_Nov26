namespace ATM_Machine;

internal class WhatsAppService : IWithdrawalNotification
{
    public void Notify(string message)
    {
        Console.WriteLine("WhatsApp sent: " + message);
    }
}
