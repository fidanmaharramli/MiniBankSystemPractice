using System;
using System.Collections.Generic;
using System.Text;

namespace MiniBankSystemPractice
{
    internal class BankAccount
    {
        public int Id { get; set; }
        public string OwnerName { get; set; }
        public double Balance { get; set; }
        public string AccountNumber { get; set; }
        public bool IsActive { get; set; }
        public BankAccount(int id, string ownerName, double balance, string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(ownerName))
            {
                throw new ArgumentException("Hesab sahbnin adi bosh ola bilmez");
            }
            if (balance < 0)
            {
                throw new ArgumentException("baslangic balance menfi ola bilmez");
            }

            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                throw new ArgumentException("Hesab nomresi bosh ola bilmez");
            }
            Id = id;
            OwnerName = ownerName.Trim();
            Balance = balance;
            AccountNumber = accountNumber.Trim();
            IsActive = true;
        }
        public void Deposit(double amount)
        {
            if (!IsActive)
            {
                Console.WriteLine("Hesab aktiv deil");
                return;
            }
            if (amount <= 0)
            {
                Console.WriteLine("mebelg 0dan boyuy olamalidi");
                return;
            }
            Balance += amount;
            Console.WriteLine($"{amount} AZN balance elave edildi");
        }
        public void Withdraw(double amount)
        {
            if (!IsActive)
            {
                Console.WriteLine("Hesab aktiv deil");
                return;
            }
            if (amount <= 0)
            {
                Console.WriteLine("Mebleg 0dan boyuy olmalıdı");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Balansda kifaet geder vesait yoxdu");
                return;
            }

            Balance -= amount;

            Console.WriteLine($"{amount} AZN hesabdan cixaildi.");
        }
        public void ShowBalance()
        {
            Console.WriteLine(
                $"Balans: {Balance} AZN");
        }

        public void ShowInfo()
        {
            Console.WriteLine();
            Console.WriteLine("===== HESAB MƏLUMATLARI =====");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Sahib: {OwnerName}");
            Console.WriteLine($"Hesab nömrəsi: {AccountNumber}");
            Console.WriteLine($"Balans: {Balance} AZN");
            Console.WriteLine($"Vəziyyət: {(IsActive ? "Aktiv" : "Bagli")}");
        }
        public void CloseAccount()
        {
            if (!IsActive)
            {
                Console.WriteLine("Hesab artig baglidi.");
                return;
            }

            IsActive = false;

            Console.WriteLine("Hesab ugurla baglandi");
        }

    }
}
