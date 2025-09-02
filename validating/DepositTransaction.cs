using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace validating
{
    internal class DepositTransaction
    {
        private Account account;
        private decimal amount;
        private bool executed = false;
        private bool success = false;
        private bool reversed = false;

        public bool Executed { get { return this.executed; } }
        public bool Success { get { return this.success; } }
        public bool Reversed { get { return this.reversed; } }

        public DepositTransaction(Account account, decimal amount)
        {
            this.account = account;
            this.amount = amount;
        }
        public void Print()
        {
            if (this.success == true)
            {
                if (this.executed == true)
                {
                    Console.WriteLine("The operation succeeded!");
                    Console.WriteLine("Deposit amount: " + this.amount.ToString("C"));
                    Console.WriteLine("Status: "+ ( this.reversed ? "Rollback detected!" : "Normal"));
                }
            }
            else Console.WriteLine("Failed to deposit!");
        }
        public void Execute()
        {
            if (this.executed == true) throw new InvalidOperationException("This transaction has already been executed.");
            if (this.amount <= 0) throw new InvalidOperationException("Deposit amount must be greater than 0");
            account.Deposit(this.amount);
            executed = true;
            success = true;
        }

        public void Rollback()
        {
            if (!executed) throw new InvalidOperationException("The deposit operation hasn't been executed yet");
            if (reversed) throw new InvalidOperationException("The operation have already reversed");
            account.Withdraw(this.amount);
            reversed = true;
        }
    }
}
