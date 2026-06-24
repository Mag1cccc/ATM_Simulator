using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BankingApplication.Services
{
    public enum TransactionType
    {
        Deposit,
        ChangePin,
        DepositCheck,
        GetAmount,
        FillAmount,
        BalanceInquiry,
        Convert
    }
    internal class Transaction
    {
        [JsonInclude]
        public DateTime TransactionDate { get; private set; }
        [JsonInclude]
        public TransactionType TransactionType { get; private set; }
        [JsonInclude]
        public decimal AmountGEL { get; private set;  }
        [JsonInclude]
        public decimal AmountUSD { get; private set; }
        [JsonInclude]
        public decimal AmountEUR { get; private set; }

        [JsonConstructor]
        public Transaction(DateTime transactionDate, TransactionType transactionType, decimal amountGEL, decimal amountUSD, decimal amountEUR)
        {
            TransactionDate = transactionDate;
            TransactionType = transactionType;
            AmountGEL = amountGEL;
            AmountUSD = amountUSD;
            AmountEUR = amountEUR;
        }
        
    }
}
