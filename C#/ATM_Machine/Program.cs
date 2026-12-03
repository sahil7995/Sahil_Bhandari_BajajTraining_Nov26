namespace ATM_Machine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount();

            ATMService atm = new ATMService(account);

            SMSService sms = new SMSService();

            WhatsAppService whatsapp = new WhatsAppService();


            // SMS subscription
            atm.WithdrawalSuccessful += sms.Notify;
            atm.WithdrawalFailed += sms.Notify;


            // WhatsApp subscription
            // atm.WithdrawalSuccessful += whatsapp.Notify;
            // atm.WithdrawalFailed += whatsapp.Notify;


            // Withdrawal amount
            atm.Withdraw(2000);

            Console.WriteLine("Remaining Balance: " + account.Balance);
        }
    
    }
}
