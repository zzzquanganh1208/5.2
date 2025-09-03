using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace validating
{
    internal class Account
    {
        private string name;
        private decimal balance;

        //Constructor
        public Account(string Name)
        {
            this.name = Name;
            this.balance = 0;
        }

        public Account(string name , decimal balance)
        {
            this.name = name;
            this.balance = balance;
        }

        public decimal Balance
        {
            get { return this.balance; }
        }
        //Property read only
        public string Name
        {
            get { return this.name; }
        }

        //Add money 
        internal void Deposit(decimal amount)
        {
                this.balance += amount;
        }

        //Withdraw money
        internal void Withdraw(decimal amount)
        {
            balance -= amount;
        }

       // Print information
        public void Print()
        {
            Console.WriteLine(".................");
            Console.WriteLine("Balance: " + this.balance.ToString("C"));
            Console.WriteLine(".................");
        }
    }
}

