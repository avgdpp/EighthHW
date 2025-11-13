using TumakovHW.BankAccount;
using TumakovHW.Song;
namespace HomeWork
{
    class Program
    {
        static void Main()
        {
            //Упражнение 9.1
            Console.WriteLine("упражнение 1");
            BankAccount bankAccount = new BankAccount();
            BankAccount bankAccount1 = new BankAccount(123);
            BankAccount bankAccount2 = new BankAccount(AccountType.credit);
            BankAccount bankAccount3 = new BankAccount(123, AccountType.credit);
            bankAccount1.Deposit(31231212);
            bankAccount1.Transfer(bankAccount, 1232);
            BankAccount.Write(bankAccount);
            BankAccount.Write(bankAccount1);
            BankAccount.Write(bankAccount2);
            BankAccount.Write(bankAccount3);
            //Упражнение 9.2
            Console.WriteLine("упражнение 2");
            foreach(var e in  bankAccount1.TransactionStory)
            {
                Console.WriteLine($"дата {e.TransactionDate}, сумма {e.Value}");
            }
            //Упражнение 9.2
            bankAccount1.Dispose("ans");
            //Домашнее задание 9.1
            Console.WriteLine("домашнее задание 9.1");
            Song song1 = new Song();
            Song song2 = new Song("в машине", "cupsize");
            Song song3 = new Song("я люблю котят", "cupsize", song2);
            Console.WriteLine($"название: {song1.Name}, автор: {song1.Author}, предыдущая песня: {song1.Prev}");
            Console.WriteLine($"название: {song2.Name}, автор: {song2.Author}, предыдущая песня: {song2.Prev}");
            Console.WriteLine($"название: {song3.Name}, автор: {song3.Author}, предыдущая песня: {song3.Prev.Name}");
        }
    }
}