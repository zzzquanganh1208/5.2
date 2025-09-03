using System.Reflection.Metadata.Ecma335;
using System.Security.Principal;

namespace validating
{
    internal class BankSystem
    {
        public enum MenuOption
        {
            AddAccount=1,
            Withdraw ,
            Deposit,
            Transfer,
            Print,
            Quit  
        }

        public static MenuOption ReadUserIput()
        {
            int choice;
            do
            {
                Console.WriteLine("-----------------");
                Console.WriteLine("1. Add new account");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Transfer");
                Console.WriteLine("5. Print");
                Console.WriteLine("6. Quit");
                Console.Write("Choose an option (1-6): ");

                string input = Console.ReadLine();
                bool valid = int.TryParse(input, out choice);

                if (valid && choice >= 1 && choice <= 6)
                {
                    break;
                }
                Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");

            } while (true);
            return (MenuOption)choice;
        }

        //Add new account
        public static void DoAddNewAcc(Bank bank)
        {
            Console.WriteLine("Your option: 1. Add new account");
            Console.Write("Enter your account's name: ");
            string name=Console.ReadLine();
            Console.Write("Enter balance: ");
            if(Decimal.TryParse(Console.ReadLine(), out decimal result))
            {
                bank.AddAccount(new Account(name, result));
            }
            else Console.WriteLine("Invalid input!\nPlease enter a number!");
        }

        //Deposit
        public static void DoDeposit(Bank bank)
        {
            Console.WriteLine("Your option: 3. Deposit");
            Console.WriteLine("-----Deposit-----");

            //Stop if the account does not exist
            Account account = FindAccount(bank);
            if (account == null) return;

            Console.Write("Please enter the deposit amount: ");
            if (Decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                DepositTransaction deposit = new DepositTransaction(account, amount);
                bank.ExecuteTransaction(deposit);
            }
            else Console.WriteLine("Invalid input!\nPlease enter a number!");
        }

        //Print
        public static void DoPrint(Bank bank)
        {
            Console.WriteLine("Your option: 5. Print");
            Console.WriteLine("-----Print-----");

            //Stop if can not find the account
            Account account= FindAccount(bank);
            if (account == null) return;

            account.Print();
        }

        //Withdraw
        public static void DoWithdraw(Bank bank)
        {
            Console.WriteLine("Your option: 2. Withdraw");
            Console.WriteLine("-----Withdraw-----");

            //Stop if the account does not exist
            Account account = FindAccount(bank);
            if (account == null) return;

            Console.Write("Please enter the deposit amount: ");
            if (Decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                WithdrawTransaction withdraw = new WithdrawTransaction(account, amount);
                bank.ExecuteTransaction(withdraw);
            }
            else Console.WriteLine("Invalid input!\nPlease enter a number!");
        }

        //Transfer 
        public static void DoTransfer(Bank bank)
        {
            Console.WriteLine("Your option: 4. Transfer");
            Console.WriteLine("-----Transfer-----");

            Console.WriteLine("Transfer from:");
            Account account1 = FindAccount(bank);
            if (account1 == null) return;

            Account account2 = FindAccount(bank);
            if (account2 == null) return;

            Console.Write("Please enter the amount: ");
            if (Decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                TransferTransaction transfer = new TransferTransaction(account1,account2, amount);
                bank.ExecuteTransaction(transfer);
            }
            else Console.WriteLine("Invalid input!\nPlease enter a number!");
        }

        //Quit
        public static bool DoQuit()
        {
            Console.WriteLine("Your option: 6. Quit"); 
            Console.WriteLine("Bye");
            return true;
        }

        //Find account
        private static Account FindAccount(Bank bank)
        {
            Console.Write("Enter an account's name: ");
            string name=Console.ReadLine();
            Account test = bank.GetAccount(name);

            if (test == null) 
                Console.WriteLine("This account does not exist in the bank");

            return test;
        }
        static void Main(string[] args)
        {
            bool loop=false;
            Bank bank = new Bank();
            Account account = new Account("Quang Anh Nguyen");
            bank.AddAccount(account);
            while (!loop)
            {
                try
                {
                    switch (ReadUserIput())
                    {
                        case MenuOption.AddAccount: DoAddNewAcc(bank); break;
                        case MenuOption.Deposit: DoDeposit(bank); break;
                        case MenuOption.Withdraw: DoWithdraw(bank); break;
                        case MenuOption.Transfer: DoTransfer(bank); break;
                        case MenuOption.Print: DoPrint(bank); break;
                        case MenuOption.Quit: loop = DoQuit(); break;
                    }
                } 
                catch (Exception e) 
                { 
                    Console.WriteLine(e); 
                }
                finally 
                { 
                    Console.ReadKey();
                    Console.Clear();
                }
               
            }
        }
    }
}
