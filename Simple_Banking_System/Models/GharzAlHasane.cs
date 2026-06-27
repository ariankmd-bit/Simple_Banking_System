using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simple_Banking_System.Models
{
    internal class GharzAlHasane : Account
    {
        public GharzAlHasane(int accountNumber, string ownerName, decimal balance) : base(accountNumber, ownerName, balance)
        {
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount > 0 && Balance >= amount)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
    }
}
}
