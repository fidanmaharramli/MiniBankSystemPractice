using System;

namespace MiniBankSystemPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank("Mini Bank", "MB001");

            bool isRunning = true;

            do
            {
                Console.WriteLine();
                Console.WriteLine("========== MINI BANK ==========");
                Console.WriteLine("1 - Yeni hesab yarat");
                Console.WriteLine("2 - Hesaba pul elave et");
                Console.WriteLine("3 - Hesabdan pul cixar");
                Console.WriteLine("4 - Balansi goster");
                Console.WriteLine("5 - Hesab haqqinda melumat");
                Console.WriteLine("6 - Hesabi bagla");
                Console.WriteLine("7 - Hesabin veziyyetini goster");
                Console.WriteLine("8 - Butun hesablarni goster");
                Console.WriteLine("0 - Proqramdan cix");
                Console.WriteLine("===============================");

                Console.Write("Seciminizi daxil edin: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Hesab ID: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("Ad ve soyad: ");
                        string ownerName = Console.ReadLine();

                        Console.Write("Baslangic balans: ");
                        double balance = double.Parse(Console.ReadLine());

                        Console.Write("Hesab nomresi: ");
                        string accountNumber = Console.ReadLine();

                        BankAccount newAccount = new BankAccount(id, ownerName, balance, accountNumber);
                        bank.AddAccount(newAccount);
                        break;

                    case "2":
                        Console.Write("Hesab ID: ");
                        int depositId = int.Parse(Console.ReadLine());

                        BankAccount depositAccount =
                            bank.FindAccount(depositId);

                        if (depositAccount == null)
                        {
                            Console.WriteLine("Hesab tapilmadi.");
                            break;
                        }

                        Console.Write("Mebleg: ");
                        double depositAmount =
                            double.Parse(Console.ReadLine());

                        depositAccount.Deposit(depositAmount);

                        break;

                    case "3":
                        Console.Write("Hesab ID: ");
                        int withdrawId = int.Parse(Console.ReadLine());

                        BankAccount withdrawAccount =
                            bank.FindAccount(withdrawId);

                        if (withdrawAccount == null)
                        {
                            Console.WriteLine("Hesab tapilmadi.");
                            break;
                        }

                        Console.Write("Mebleg: ");
                        double withdrawAmount =
                            double.Parse(Console.ReadLine());

                        withdrawAccount.Withdraw(
                            withdrawAmount);

                        break;

                    case "4":
                        Console.Write("Hesab ID: ");
                        int balanceId = int.Parse(Console.ReadLine());

                        BankAccount balanceAccount =
                            bank.FindAccount(balanceId);

                        if (balanceAccount == null)
                        {
                            Console.WriteLine("Hesab tapilmadi.");
                            break;
                        }

                        balanceAccount.ShowBalance();

                        break;

                    case "5":
                        Console.Write("Hesab ID: ");
                        int infoId = int.Parse(Console.ReadLine());

                        BankAccount infoAccount =
                            bank.FindAccount(infoId);

                        if (infoAccount == null)
                        {
                            Console.WriteLine("Hesab tapilmadi.");
                            break;
                        }

                        infoAccount.ShowInfo();

                        break;

                    case "6":
                        Console.Write("Hesab ID: ");
                        int closeId = int.Parse(Console.ReadLine());

                        BankAccount closeAccount =
                            bank.FindAccount(closeId);

                        if (closeAccount == null)
                        {
                            Console.WriteLine("Hesab tapilmadi.");
                            break;
                        }

                        closeAccount.CloseAccount();

                        break;

                    case "7":
                        Console.Write("Hesab ID: ");
                        int statusId = int.Parse(Console.ReadLine());

                        BankAccount statusAccount =
                            bank.FindAccount(statusId);

                        if (statusAccount == null)
                        {
                            Console.WriteLine("Hesab tapilmadi.");
                            break;
                        }

                        Console.WriteLine(
                            statusAccount.IsActive? "Hesab aktivdir.": "Hesab baglidir.");

                        break;

                    case "8":
                        bank.ShowAllAccounts();
                        break;

                    case "0":
                        isRunning = false;

                        Console.WriteLine("Proqram dayandirildi.");


                        break;

                    default:
                        Console.WriteLine("Yanlis secim etdiniz.");

                        break;
                }

            } while (isRunning);
        }
    }
}