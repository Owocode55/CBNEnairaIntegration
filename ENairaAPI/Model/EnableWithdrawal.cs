using System;
using System.ComponentModel.DataAnnotations;

namespace ENairaAPI.Model
{
    public class EnableWithdrawal
    {
        public DateTime Expiry { get; set; }
        public string Message { get; set; }
        public string State { get; set; }
    }

    public class CommerceToken
    {
        [Required]
        public string ClientID { get; set; }

        [Required]
        public string Token { get; set; }  
    }

    public class MerchantToken
    {
        [Required]
        public string ClientID { get; set; }
        [Required]
        public string Token { get; set; } 
    }

    public class EnableWithdrawalData 
    {
        public EnableWithdrawal EnableWithdrawal { get; set; }
    }
    public class EnableWithdrawalInput
    {
        public bool EnableWithdrawal { get; set; }
    }
    public class EnableWithdrawalRequest 
    {
        public EnableWithdrawalInput Input { get; set; }  
    }
}
