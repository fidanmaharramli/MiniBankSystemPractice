using System;

namespace MiniBankSystemPractice
{
    internal class Bank
    {
        public string Name { get; set; }

        public string BankCode { get; set; }

        private BankAccount[] accounts;

        public Bank(string name, string bankCode)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Bank adi bos ola bilmez.");
            }

            if (string.IsNullOrWhiteSpace(bankCode))
            {
                throw new ArgumentException("Bank kodu bos ola bilmez.");
            }

            Name = name.Trim();
            BankCode = bankCode.Trim();

            accounts = new BankAccount[0];
        }

        public void AddAccount(BankAccount account)
        {
            if (account == null)
            {
                throw new ArgumentNullException("Hesab bos ola bilmez.");
            }

            BankAccount existingAccount =
                FindAccount(account.Id);

            if (existingAccount != null)
            {
                Console.WriteLine("Bu ID ile hesab artiq movcuddur.");
                return;
            }

            Array.Resize(ref accounts, accounts.Length + 1);

            accounts[accounts.Length - 1] = account;

            Console.WriteLine("Hesab banka ugurla elave edildi.");
        }

        public BankAccount FindAccount(int id)
        {
            for (int i = 0; i < accounts.Length; i++)
            {
                if (accounts[i].Id == id)
                {
                    return accounts[i];
                }
            }

            return null;
        }

        public void ShowAllAccounts()
        {
            if (accounts.Length == 0)
            {
                Console.WriteLine("Bankda hec bir hesab yoxdur.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("===== BANK HESABLARI =====");
            for (int i = 0; i < accounts.Length; i++)
            {
                Console.WriteLine($"ID: {accounts[i].Id} | " + $"Sahib: {accounts[i].OwnerName} | " +$"Balans: {accounts[i].Balance} AZN");
            }
        }
    }
}