namespace TumakovHW.BankTransaction
{
    internal class BankTransaction
    {
        public DateTime TransactionDate { get; }
        public decimal Value { get ; }
        public BankTransaction(decimal value)
        {
            TransactionDate = DateTime.Now;
            Value = value;
        }
    }
}
