namespace ConsoleApp9
{
    /*Card (abstract class) (конструктор приймає комісію), баланс, сума списання
     * abstract метод СписанняБаланса * MonoBankCard, PrivateBankCard, ABankCard 
     * Зробити клас ATM  і метод класа який на вхід приймає картку банка і робить списання коштів*/
    abstract class Card
    {
        public string BankName { get; private set; }
        public double Balance { get; protected set; }
        public double Commission { get; private set; }
        public double LastWithdrawAmount { get; protected set; }

        public Card(string bankName, double commission, double initialBalance)
        {
            BankName = bankName;
            Commission = commission;
            Balance = initialBalance;
            Console.WriteLine($"{BankName} card created. Initial balance: {Balance}, commission: {Commission}");
        }
        public abstract void Withdraw(double amount);
    }
    class MonoBankCard : Card
    {
        public MonoBankCard(double commission, double initialBalance)
            : base("MonoBank", commission, initialBalance) { }

        public override void Withdraw(double amount)
        {
            double total = amount + Commission;
            if (Balance >= total)
            {
                Balance -= total;
                LastWithdrawAmount = amount;
                Console.WriteLine($"{BankName}: Withdrawn {amount}, commission {Commission}, remaining balance {Balance}");
            }
            else
            {
                Console.WriteLine($"{BankName}: Not enough balance!");
            }
        }
    }

    class PrivateBankCard : Card
    {
        public PrivateBankCard(double commission, double initialBalance)
            : base("PrivateBank", commission, initialBalance) { }

        public override void Withdraw(double amount)
        {
            double total = amount + Commission;
            if (Balance >= total)
            {
                Balance -= total;
                LastWithdrawAmount = amount;
                Console.WriteLine($"{BankName}: Withdrawn {amount}, commission {Commission}, remaining balance {Balance}");
            }
            else
            {
                Console.WriteLine($"{BankName}: Not enough balance!");
            }
        }
    }

    class ABankCard : Card
    {
        public ABankCard(double commission, double initialBalance)
            : base("ABank", commission, initialBalance) { }

        public override void Withdraw(double amount)
        {
            double total = amount + Commission;
            if (Balance >= total)
            {
                Balance -= total;
                LastWithdrawAmount = amount;
                Console.WriteLine($"{BankName}: Withdrawn {amount}, commission {Commission}, remaining balance {Balance}");
            }
            else
            {
                Console.WriteLine($"{BankName}: Not enough balance!");
            }
        }
    }


    class ATM
    {
        public void ProcessWithdrawal(Card card, double amount)
        {
            Console.WriteLine($"\nATM: {card.BankName} card balance before withdrawal: {card.Balance}");
            card.Withdraw(amount);
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            MonoBankCard mono = new MonoBankCard(1, 300);
            PrivateBankCard privat = new PrivateBankCard(4, 500);
            ABankCard abank = new ABankCard(2, 200);

            ATM atm = new ATM();

            atm.ProcessWithdrawal(mono, 100);
            atm.ProcessWithdrawal(privat, 50);
            atm.ProcessWithdrawal(abank, 99);
        }
    }
}
