using BankingApplication.Services;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BankingApplication.Models
{
    internal class BankService
    {
        public static User PerformVerification()
        {
            Console.WriteLine("Hello, please enter card number: for exp(1234-5678-9101-1345) ");
            var cardNumber = Console.ReadLine();
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("Hello, please enter expiration date: for exp(12/25) ");
            var expirationDate = Console.ReadLine();
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("Hello, please enter CVC: for exp(123) ");
            var cvc = Console.ReadLine();
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("Hello, please enter your 4-digit PIN: ");
            var pinCode = Console.ReadLine()?.Trim();

            User user;

            try
            {
                var filePath = GetDatabasePath();
                var jsonContent = File.ReadAllText(filePath);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new JsonStringEnumConverter() }
                };

                user = JsonSerializer.Deserialize<User>(jsonContent, options);
            }
            catch (FileNotFoundException ex)
            {
                Log.Error(ex, "The user database file could not be found.");
                Console.WriteLine("The user database file could not be found.");
                return null;
            }

            catch (DirectoryNotFoundException ex)
            {
                Log.Error(ex, "The user database directory could not be found.");
                Console.WriteLine("The user database directory could not be found.");
                return null;
            }
            catch (JsonException ex)
            {
                Log.Error(ex, "The user database file is corrupted or in the wrong format.");
                Console.WriteLine("The user database file is corrupted or in the wrong format.");
                return null;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An unexpected error occurred while accessing the database.");
                Console.WriteLine("An unexpected error occurred while accessing the database.");
                return null;
            }

            if (user != null && user.Card != null && cardNumber == user.Card.CardNumber && expirationDate == user.Card.ExpirationDate && cvc == user.Card.CVC && pinCode == user.PinCode?.Trim())
            {
                Log.Information("User {CardNumber} logged in successfully", user.Card.CardNumber);
             
                Console.BackgroundColor = ConsoleColor.Green;
                Console.WriteLine("Success!");
                Console.ResetColor();
                return user;
            }
            else
            {
                Log.Warning("Failed login attempt for card: {CardNumber}", cardNumber);
            }

            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Authorization Failed.");
            Console.ResetColor();

            return null;
        }

        public static void ProcessWithdrawal(User user)
        {
            Console.WriteLine("Choose currency: 1. GEL, 2. USD, 3. EUR");
            string choice = Console.ReadLine();
            string currency = choice switch { "1" => "GEL", "2" => "USD", "3" => "EUR", _ => "" };

            if (string.IsNullOrEmpty(currency))
            {
                Console.WriteLine("Invalid currency choice!");
                return;
            }

            Console.WriteLine("Enter amount:");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount!");
                return;
            }

            decimal balance = currency switch
            {
                "GEL" => user.GetGelBalance(),
                "USD" => user.GetUsdBalance(),
                "EUR" => user.GetEurBalance(),
                _ => 0
            };

            if (balance < amount)
            {
                Console.WriteLine("Insufficient funds!");
                return;
            }

            var transaction = currency switch
            {
                "GEL" => new Transaction(DateTime.Now, TransactionType.GetAmount, -amount, 0, 0),
                "USD" => new Transaction(DateTime.Now, TransactionType.GetAmount, 0, -amount, 0),
                "EUR" => new Transaction(DateTime.Now, TransactionType.GetAmount, 0, 0, -amount),
                _ => null
            };

            if (transaction != null)
            {
                user.TransactionHistory.Add(transaction);
                if (SaveUserToFile(user))
                {
                    Log.Information("User {CardNumber} withdrew {Amount} {Currency}", user.Card.CardNumber, amount, currency);
                    Console.WriteLine("Withdrawal successful!");
                }
                else
                {
                    Log.Warning("User {CardNumber} failed to save withdrawal of {Amount} {Currency}", user.Card.CardNumber, amount, currency);
                    user.TransactionHistory.Remove(transaction);
                    Console.WriteLine("Data could not be saved. Please try again.");
                }
            }
        }
        public static void ViewBalance(User user)
        {
            var balanceGEL = user.GetGelBalance();
            var balanceUSD = user.GetUsdBalance();
            var balanceEUR = user.GetEurBalance();

            Console.WriteLine("\n--- Your current balance ---");
            Console.WriteLine($"GEL: {balanceGEL:F2}");
            Console.WriteLine($"USD: {balanceUSD:F2}");
            Console.WriteLine($"EUR: {balanceEUR:F2}");
            Console.WriteLine("----------------------------");
        }

        public static void ShowLastFiveOperations(User user)
        {
            Console.WriteLine("\n--- Last 5 Operations ---");

            var lastFive = user.TransactionHistory
                .OrderByDescending(t => t.TransactionDate)
                .Take(5);

            if (!lastFive.Any())
            {
                Console.WriteLine("No operations found.");
            }
            else
            {
                foreach (var t in lastFive)
                {
                    var amounts = new List<string>();

                    if (t.AmountGEL != 0) amounts.Add($"{t.AmountGEL:F2} GEL");
                    if (t.AmountUSD != 0) amounts.Add($"{t.AmountUSD:F2} USD");
                    if (t.AmountEUR != 0) amounts.Add($"{t.AmountEUR:F2} EUR");

                    string display = amounts.Count > 0 ? string.Join(", ", amounts) : "0.00";

                    Console.WriteLine($"{t.TransactionDate:yyyy-MM-dd HH:mm} | {t.TransactionType,-15} | {display}");
                }
            }
            Console.WriteLine("-------------------------");
        }

        public static void DepositMoney(User user)
        {
            Console.WriteLine("Select currency:");
            Console.WriteLine("1. GEL\n2. USD\n3. EUR");
            var choice = Console.ReadLine();

            Console.WriteLine("Enter amount:");
            if (!decimal.TryParse(Console.ReadLine(), out var amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount!");
                return;
            }

            Transaction newTransaction = choice switch
            {
                "1" => new Transaction(DateTime.Now, TransactionType.Deposit, amount, 0, 0),
                "2" => new Transaction(DateTime.Now, TransactionType.Deposit, 0, amount, 0),
                "3" => new Transaction(DateTime.Now, TransactionType.Deposit, 0, 0, amount),
                _ => null
            };

            if (newTransaction != null)
            {
                user.TransactionHistory.Add(newTransaction);
                SaveUserToFile(user);
                Console.WriteLine("Deposit successful!");
            }
            else
            {
                Console.WriteLine("Invalid currency choice!");
            }
        }

        public static void ChangePinCode(User user)
        {
            Console.WriteLine("Enter your current PIN code:");
            string currentPin = Console.ReadLine();

            if (currentPin != user.PinCode.Trim())
            {
                
                Console.WriteLine("Incorrect current PIN!");
                return;
            }

            Console.WriteLine("Enter new 4-digit PIN:");
            string newPin = Console.ReadLine();

            Console.WriteLine("Confirm new PIN:");
            string confirmPin = Console.ReadLine();

            if (string.IsNullOrEmpty(newPin) || newPin.Length != 4 || newPin != confirmPin)
            {
                Console.WriteLine("PINs do not match or invalid format!");
                return;
            }

            user.SetPinCode(newPin);

            if (SaveUserToFile(user))
            {
                Log.Information("User {CardNumber} successfully changed PIN", user.Card.CardNumber);
                Console.WriteLine("PIN code changed successfully!");
            }
            else
            {
                user.SetPinCode(currentPin);
                Console.WriteLine("Failed to save PIN. Please try again.");
            }
        }

        public static void ConvertCurrency(User user)
        {

            Console.WriteLine("Select source currency: 1. GEL, 2. USD, 3. EUR");
            string fromChoice = Console.ReadLine();

            Console.WriteLine("Select target currency: 1. GEL, 2. USD, 3. EUR");
            string toChoice = Console.ReadLine();

            string from = fromChoice switch { "1" => "GEL", "2" => "USD", "3" => "EUR", _ => "" };
            string to = toChoice switch { "1" => "GEL", "2" => "USD", "3" => "EUR", _ => "" };

            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to) || from == to)
            {
                Console.WriteLine("Invalid selection!");
                return;
            }

            Console.WriteLine($"You are converting from {from} to {to}. Enter amount:");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amt) || amt <= 0)
            {
                Console.WriteLine("Invalid amount!");
                return;
            }

            decimal rate = GetRate(from, to);
            decimal result = amt * rate;


            Console.WriteLine($"\n--- Conversion Result ---");
            Console.WriteLine($"{amt} {from} = {result:F2} {to} (Rate: {rate})");
            Console.WriteLine("-------------------------");

            Console.WriteLine("Do you want to confirm this transaction? (y/n)");
            if (Console.ReadLine()?.ToLower() == "y")
            {

                decimal balance = from switch { "GEL" => user.TransactionHistory.Sum(x => x.AmountGEL), "USD" => user.TransactionHistory.Sum(x => x.AmountUSD), "EUR" => user.TransactionHistory.Sum(x => x.AmountEUR), _ => 0 };

                if (balance >= amt)
                {

                    var withdraw = new Transaction(DateTime.Now, TransactionType.Convert, from == "GEL" ? -amt : 0, from == "USD" ? -amt : 0, from == "EUR" ? -amt : 0);
                    var deposit = new Transaction(DateTime.Now, TransactionType.Convert, to == "GEL" ? result : 0, to == "USD" ? result : 0, to == "EUR" ? result : 0);

                    user.TransactionHistory.Add(withdraw);
                    user.TransactionHistory.Add(deposit);

                    SaveUserToFile(user);

                    Console.WriteLine("Transaction completed successfully!");
                }
                else
                {
                    Console.WriteLine("Insufficient funds!");
                }
            }
            else
            {
                Console.WriteLine("Transaction cancelled.");
            }
        }

        public static decimal GetRate(string from, string to)
        {
            if (from == "USD" && to == "GEL") return 2.61m;
            if (from == "USD" && to == "EUR") return 0.86m;
            if (from == "EUR" && to == "GEL") return 2.96m;
            if (from == "EUR" && to == "USD") return 1.11m;
            if (from == "GEL" && to == "USD") return 0.37m;
            if (from == "GEL" && to == "EUR") return 0.33m;
            return 1.0m;
        }

        public static string GetDatabasePath()
        {
        
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDirectory, @"..\..\..\"));
            var folder = Path.Combine(projectRoot, "DataPersistence");
            if(!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            return Path.Combine(folder, "Database.json");
        }

        public static bool SaveUserToFile(User user)
        {
            var path = GetDatabasePath();
            var directory = Path.GetDirectoryName(path);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };
                var jsonString = JsonSerializer.Serialize(user, options);

                File.WriteAllText(path, jsonString);
                return true;
            }
            catch (DirectoryNotFoundException ex)
            {
                Log.Error(ex, "The directory to store the data could not be found.");
                Console.WriteLine("The directory to store the data could not be found.");
                return false;
            }
            catch (IOException ex)
            {
                Log.Error(ex, "An I/O error occurred while saving the data.");
                Console.WriteLine("An I/O error occurred while saving the data.");
                return false;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An unexpected error occurred while saving the data.");
                Console.WriteLine("An unexpected error occurred while saving the data.");
                return false;
            }
        }
    }
}
