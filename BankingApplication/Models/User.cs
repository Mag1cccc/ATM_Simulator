using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BankingApplication.Services
{
    internal class User
    {
        [JsonInclude]
        public string FirstName { get; private set; }
        [JsonInclude]
        public string LastName { get; private set; }
     
        [JsonPropertyName("pinCode")]
        [JsonInclude]
        public string PinCode { get;  set; }
        [JsonPropertyName("cardDetails")]
        [JsonInclude]
        public CardDetails Card { get; private set; }
        [JsonInclude]
        public List<Transaction> TransactionHistory { get; private set; }

        [JsonConstructor]
        public User(string firstName, string lastName, string pinCode, CardDetails card, List<Transaction> transactionHistory)
        {
            FirstName = firstName;
            LastName = lastName;
            PinCode = pinCode;
            Card = card;
            TransactionHistory = transactionHistory ?? new List<Transaction>();
        }

        public void SetPinCode(string newPin)
        {
            PinCode = newPin;
        }

        public decimal GetGelBalance()
        {
            return TransactionHistory.Sum(x => x.AmountGEL);
        }

        public decimal GetUsdBalance()
        {
            return TransactionHistory.Sum(x => x.AmountUSD);
        }

        public decimal GetEurBalance()
        {
            return TransactionHistory.Sum(x => x.AmountEUR);
        }

    }
}
