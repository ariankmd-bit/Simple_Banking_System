using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simple_Banking_System.Models
{
    internal class Jari : Account
    {
        public Jari(int accountNumber, string ownerName, decimal balance) : base(accountNumber, ownerName, balance)
        {
        }
        public override bool Withdraw(decimal amount)
        {
            if (amount > 0 && Balance - amount >= -100000)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
    }
}

