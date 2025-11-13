using TumakovHW.BankTransaction;
namespace TumakovHW.BankAccount
{
    internal class BankAccount
    {
        private Guid _id;
        private decimal _balance;
        private AccountType? _type;
        public Queue<BankTransaction.BankTransaction> TransactionStory { get; }
        public BankAccount()
        {
            _id = Guid.NewGuid();
            _balance = 0;
            _type = null;
            TransactionStory = new Queue<BankTransaction.BankTransaction>();
        }
        public BankAccount(decimal balance) 
        {
            _id = Guid.NewGuid();
            _balance = balance;
            _type = null;
            TransactionStory = new Queue<BankTransaction.BankTransaction>();
        }
        public BankAccount (AccountType type)
        {
            _id = Guid.NewGuid();
            _balance = 0;
            _type = type;
            TransactionStory = new Queue<BankTransaction.BankTransaction>();
        }
        public BankAccount (decimal balance, AccountType type)
        {
            _id = Guid.NewGuid();
            _type = type;
            _balance = balance;
            TransactionStory = new Queue<BankTransaction.BankTransaction>();
        }
        public static void Write(BankAccount usersAccount)
        {
            Console.WriteLine($"айди: {usersAccount._id}, баланс: {usersAccount._balance}, тип счета: {usersAccount._type}");
        }
        public void Deposit(decimal value)
        {
            if (value > 10)
            {
                _balance += value;
                TransactionStory.Enqueue(new BankTransaction.BankTransaction(value));
            }
            else
            {
                Console.WriteLine("введеная вами сумма меньше минимально возможной");
            }
        }
        public void Withdraw(decimal value)
        {
            if (value > 0 && value <= _balance)
            {
                _balance -= value;
                TransactionStory.Enqueue(new BankTransaction.BankTransaction(-1 * value));
            }
            else
            {
                Console.WriteLine("ошибка операции");
            }
        }

        public void Transfer(BankAccount target, decimal value)
        {
            if (_balance < value || value < 10)
            {
                Console.WriteLine("ошибка операции");
            }
            else
            {
                _balance -= value;
                target._balance += value;
                Console.WriteLine($"операция прошла успешна, баланс счета {_id} увеличен на {value}");
                BankAccount.Write(target);
                TransactionStory.Enqueue(new BankTransaction.BankTransaction(-1 * value));


            }
        }
        public void Dispose(string name)
        {
            string directory = $"{Directory.GetCurrentDirectory() + "\\..\\..\\.."}\\{name}.txt";
            File.WriteAllLines(directory, TransactionStory.Select(e => $"дата {e.TransactionDate}, сумма {e.Value}"));
            GC.SuppressFinalize(this);
        }
    }
}
