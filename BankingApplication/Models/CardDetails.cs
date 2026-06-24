using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BankingApplication.Services
{
    internal class CardDetails
    {
        [JsonInclude]
        public string CardNumber { get; private set; }
        [JsonInclude]
        public string ExpirationDate { get; private set; }
        [JsonInclude]
        public string CVC { get; private set; }
        [JsonConstructor]
        public CardDetails(string cardNumber, string expirationDate, string cvc)
        {
            CardNumber = cardNumber;
            ExpirationDate = expirationDate;
            CVC = cvc;
        }

    }
}
