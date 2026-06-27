using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simple_Banking_System.Models
{
    internal class Account
    {
        public int AccountNumber { get; set; }
        public string OwnerName { get; set; }
        protected decimal Balance { get; set; }
        public Account(int accountNumber, string ownerName, decimal balance)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            Balance = balance;

        }
        public abstract bool Withdraw(decimal amount);
        public bool Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                return true;
            }
            return false;
        }
        public decimal GetBalance()
        {
            return Balance;
        }

    }
}

