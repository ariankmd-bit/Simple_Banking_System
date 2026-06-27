using Simple_Banking_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simple_Banking_System.Services
{
    internal class BankService
    {
        private List<Account> Accounts = new List<Account>();
        public void AddAccount(Account account)
        {
            Accounts.Add(account);
        }
        public Account FindAccount(int accountNumber)
        {
            return Accounts.FirstOrDefault(x => x.AccountNumber == accountNumber);
        }
        public bool DepositToAccount(int accountNumber, decimal amount)
        {
            var wantedAccount = FindAccount(accountNumber);
            if (wantedAccount != null)
            {
                wantedAccount.Deposit(amount);
                return true;
            }
            return false;
        }
        public bool WithDrawAccount(int accountNumber, decimal amount)
        {
            var wantedAccount = FindAccount(accountNumber);
            if (wantedAccount != null)
            {
                wantedAccount.Withdraw(amount);
                return true;
            }

            return false;
        }
        public decimal? ShowBalance(int accountNumber)
        {
            var wantedAccount = FindAccount(accountNumber);
            if (wantedAccount != null)
            {
                return wantedAccount.GetBalance();
            }
            return null;
        }
    }
}

