using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace validating
{
    internal class TransferTransaction
    {
        private Account fromAccount;
        private Account toAccount;
        private decimal amount;
        private DepositTransaction deposit;
        private WithdrawTransaction withdraw;
        private bool executed = false;
        private bool reversed = false;

        public bool Executed { get { return this.executed; } }
        public bool Success { get { return deposit.Success && withdraw.Success; } }
        public bool Reversed { get { return this.reversed; } }
        public TransferTransaction(Account fromAccount, Account toAccount, decimal amount)
        {
            this.fromAccount = fromAccount;
            this.toAccount = toAccount;
            this.amount = amount;
        }

        public void Print()
        {
            if (Success)
            {
                if (reversed) Console.WriteLine("Transferred " + this.amount.ToString("C") + " from" + toAccount.Name + "'s account to" + fromAccount.Name + "'s account");
                else if (executed) Console.WriteLine("Transferred " + this.amount.ToString("C") + " from " + fromAccount.Name + "'s account to " + toAccount.Name + "'s account");
                
                
            }
            else Console.WriteLine("Failed!");
        }

        public void Execute()
        {
            if (executed) throw new InvalidOperationException("This transaction has already been executed.");
            if (fromAccount.Balance < amount) throw new InvalidOperationException("Insufficient balance");
            withdraw = new WithdrawTransaction(fromAccount, amount);
            withdraw.Execute();
            if (withdraw.Success) this.executed = true;
            deposit = new DepositTransaction(toAccount, amount);
            deposit.Execute();
        }

        public void Rollback()
        {
            if (!this.Success) throw new InvalidOperationException("The original transfer transaction has not been successfully completed");
            if (reversed) throw new InvalidOperationException("The transaction has been already reversed");
            withdraw = new WithdrawTransaction(toAccount, amount);
            withdraw.Execute();
            if (withdraw.Success) this.reversed = true;
            deposit = new DepositTransaction(fromAccount, amount);
            deposit.Execute();
        }
    }
}
