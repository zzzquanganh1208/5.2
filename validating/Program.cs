using System.Security.Principal;

namespace validating
{
    internal class BankSystem
    {
        public enum MenuOption
        {
            Withdraw =1,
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
                Console.WriteLine("1. Withdraw");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Transfer");
                Console.WriteLine("4. Print");
                Console.WriteLine("5. Quit");
                Console.Write("Choose an option (1-5): ");

                string input = Console.ReadLine();
                bool valid = int.TryParse(input, out choice);

                if (valid && choice >= 1 && choice <= 5)
                {
                    break;
                }
                Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");

            } while (true);
            return (MenuOption)choice;
        }

        //Deposit
        public static void DoDeposit(Account account)
        {
            Console.WriteLine("Your option: 2. Deposit");
            Console.Write("Please enter the deposit amount: ");
            if (Decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                DepositTransaction deposit = new DepositTransaction(account, amount);
                deposit.Execute();
                deposit.Print();
                Console.WriteLine("Enter 'rollback' if you regret or any buttons to reject: ");
                if (Console.ReadLine() == "rollback")
                {
                    deposit.Rollback();
                    deposit.Print();
                }

            }
            else Console.WriteLine("Invalid input!\nPlease enter a number!");
        }

        //Print
        public static void DoPrint(Account account,Account account2)
        {
            Console.WriteLine("Your option: 4. Print");
            Console.WriteLine("\n[Name: " + account.Name + "]");
            account.Print();
            Console.WriteLine("\n[Name: " + account2.Name + "]");
            account2.Print();
        }

        //Withdraw
        public static void DoWithdraw(Account account)
        {
            Console.WriteLine("Your option: 1. Withdraw");
            Console.Write("Please enter the withdraw amount: ");
            if (Decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                WithdrawTransaction withdraw = new WithdrawTransaction(account,amount);
                withdraw.Execute();
                withdraw.Print();
                Console.WriteLine("Enter 'rollback' if you regret or any buttons to reject: ");
                if (Console.ReadLine() == "rollback")
                {
                    withdraw.Rollback();
                    withdraw.Print();
                }

            }
            else Console.WriteLine("Invalid input!\nPlease enter a number!");
        }

        //Transfer 
        public static void DoTransfer(Account account1, Account account2)
        {
            Console.WriteLine("Your option: 3. Transfer");
            Console.Write("Please enter the amount: ");
            if (Decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                TransferTransaction transfer = new TransferTransaction(account1,account2, amount);
                transfer.Execute();
                transfer.Print();
                Console.WriteLine("Enter 'rollback' if you regret or click 'enter' to reject: ");
                if (Console.ReadLine() == "rollback")
                {
                    transfer.Rollback();
                    transfer.Print();
                }

            }
            else Console.WriteLine("Invalid input!\nPlease enter a number!");
        }

        //Quit
        public static bool DoQuit()
        {
            Console.WriteLine("Your option: 5. Quit"); 
            Console.WriteLine("Bye");
            return true;
        }
        static void Main(string[] args)
        {
            bool loop=false;
            Account account = new Account("Quang Anh Nguyen");
            Account account2 = new Account("Peter");
            while (!loop)
            {
                try
                {
                    switch (ReadUserIput())
                    {
                        case MenuOption.Deposit: DoDeposit(account); break;
                        case MenuOption.Withdraw: DoWithdraw(account); break;
                        case MenuOption.Transfer: DoTransfer(account, account2); break;
                        case MenuOption.Print: DoPrint(account, account2); break;
                        case MenuOption.Quit: loop = DoQuit(); break;
                    }
                } catch (Exception e) { Console.WriteLine(e); }
                finally { Console.WriteLine(); }
               
            }
        }
    }
}
