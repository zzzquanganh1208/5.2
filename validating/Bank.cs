using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace validating
{
    internal class Bank
    {
        private List<Account> accounts;
        
        //Constructor
        public Bank() 
        {
            accounts = new List<Account>();
        }

        //Call this method to add an account in this bank
        public void AddAccount(Account account)
        {
           accounts.Add(account);
        }

        //Check the exsistence of an account in this bank
        public Account GetAccount(string name)
        {
            foreach (Account account_test in accounts)
            {
                if (account_test.Name == name) return account_test;
                
            }
            //return null if that account doesnt appear in the bank
            return null;
        }

        //overloading method
        //deposit
        public void ExecuteTransaction(DepositTransaction transaction)
        {
            transaction.Execute();
            transaction.Print();
            Console.WriteLine("Enter 'rollback' if you regret or any buttons to reject: ");
            if (Console.ReadLine() == "rollback")
            {
                transaction.Rollback();
                transaction.Print();
            }
        }

        //withdraw
        public void ExecuteTransaction(WithdrawTransaction transaction)
        {
            transaction.Execute();
            transaction.Print();
            Console.WriteLine("Enter 'rollback' if you regret or any buttons to reject: ");
            if (Console.ReadLine() == "rollback")
            {
                transaction.Rollback();
                transaction.Print();
            }
        }

        //transfer
        public void ExecuteTransaction(TransferTransaction transaction)
        {
            transaction.Execute();
            transaction.Print();
            Console.WriteLine("Enter 'rollback' if you regret or any buttons to reject: ");
            if (Console.ReadLine() == "rollback")
            {
                transaction.Rollback();
                transaction.Print();
            }
        }
    }
}
