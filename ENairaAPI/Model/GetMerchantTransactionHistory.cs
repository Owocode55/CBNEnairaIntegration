using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Model
{
    public class GetMerchantTransactionHistory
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

    public class GetMerchantTransactionHistoryData
    {
        public string Cursor { get; set; }
        public GetMerchantTransactionHistory Node { get; set; }
    }

    public class AllMerchantTransaction
    {
        public List<GetMerchantTransactionHistoryData> Edges { get; set; }
    }

    public class GetMerchantTransactionHistoryFullResponse
    {
        public AllMerchantTransaction AllTransactionsForMerchant { get; set; }  
    }

    public class GetMerchantTransactionHistoryRequest
    {
        public string ClientID { get; set; }
        public string Token { get; set; }
        public int NumberOfRecord { get; set; }
    }

    public class GetMerchantTransactionHistoryVariable 
    {
        public int First { get; set; }
    }

}
