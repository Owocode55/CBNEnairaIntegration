using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Model
{
    public class GetCommerceTransactionHistory
    {
        public string Amount { get; set; } 
        public string CurrencyCode { get; set; }
        public string CurrentState { get; set; }
        public string FeeAmount { get; set; }
        public string Guid { get; set; }
        public DateTime InsertedAt { get; set; }
        public object InvoiceGuid { get; set; }
        public string TransactionWalletAddress { get; set; }
        public string Type { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class GetCommerceTransactionHistoryData
    {
        public string Cursor { get; set; }
        public GetCommerceTransactionHistory Node { get; set; }
    }

    public class AllTransaction
    {
        public List<GetCommerceTransactionHistoryData> Edges { get; set; }
    }

    public class GetCommerceTransactionHistoryFullResponse 
    {
        public AllTransaction AllTransaction { get; set; }
    }

    public class GetCommerceTransactionHistoryRequest
    {
        public string ClientID { get; set; }
        public string Token { get; set; }
        public int NumberOfRecord { get; set; } 
    }

    public class GetCommerceTransactionHistoryVariable  
    {
        public int First { get; set; } 
    }


    }
