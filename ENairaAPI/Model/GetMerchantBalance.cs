using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Model
{
    public class GetMerchantWallet
    {
        public string Alias { get; set; }
        public string Balance { get; set; }
        public string Guid { get; set; }
        public string Label { get; set; }
        public bool Published { get; set; }
        public DateTime WithdrawalPreauthExpiry { get; set; }
        public string WithdrawalPreauthState { get; set; }
    }

    public class GetMerchantBalanceData 
    {
        public GetMerchantWallet GetMerchantWallet { get; set; } 
    }
}
