using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Model
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
    public class CommerceWalletInfo
    {
        public string CurrencyCode { get; set; }
        public string KycStatus { get; set; }
        public string WalletAddress { get; set; }
        public string WalletBalance { get; set; }
        public string WalletType { get; set; }
        public DateTime WithdrawalPreauthExpiry { get; set; }
        public string WithdrawalPreauthState { get; set; }
    }

    public class GetBalanceData 
    {
        public CommerceWalletInfo CommerceWalletInfo { get; set; }
    }

    public class GetBalanceResponse 
    {
        public GetBalanceData Data { get; set; }
    }


}
