using BankingApplication.Services;
using BankingApplication.Models;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Serilog;

namespace BankingApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../logs/bank_logs.txt");
            Log.Logger = new LoggerConfiguration()
                             .MinimumLevel.Debug()
                             .WriteTo.Console()
                             .WriteTo.File(logPath, rollingInterval: RollingInterval.Day)
                             .CreateLogger();

            try
            {
                Log.Information("--- ATM Application Started ---");
                var loggedInUser = BankService.PerformVerification();

                if (loggedInUser == null)
                {
                    return;
                }

                var isRunning = true;

                while (isRunning)
                {
                    Console.WriteLine("------- Select an operation ------- \n");
                    Console.WriteLine("1. View balance");
                    Console.WriteLine("2. Withdraw money from the account");
                    Console.WriteLine("3. Last 5 operations");
                    Console.WriteLine("4. Deposit money into the account");
                    Console.WriteLine("5. Change PIN code");
                    Console.WriteLine("6. Currency conversion");
                    Console.WriteLine("0. Exit");

                    var choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            BankService.ViewBalance(loggedInUser);
                            break;

                        case "2":
                            BankService.ProcessWithdrawal(loggedInUser);
                            break;

                        case "3":
                            BankService.ShowLastFiveOperations(loggedInUser);
                            break;

                        case "4":
                            BankService.DepositMoney(loggedInUser);
                            break;

                        case "5":
                            BankService.ChangePinCode(loggedInUser);
                            break;

                        case "6":
                            BankService.ConvertCurrency(loggedInUser);
                            break;

                        case "0":

                            Console.WriteLine("Exit...");
                            isRunning = false;
                            break;

                        default:
                            Console.WriteLine("Wrong Choice");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "The application terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush(); 
            }
        }        

    }
}
