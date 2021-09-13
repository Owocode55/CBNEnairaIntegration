using System;
using System.ComponentModel.DataAnnotations;

namespace ENairaAPI.Model
{
    public class CreateCommerceWithdrawalInputWithToken
    {
        [Required]
        public string ClientID { get; set; }
        [Required]
        public string OrganisationToken { get; set; }
        [Required]
        public string Amount { get; set; }
        [Required]
        public string SourceCommerceWalletGuid { get; set; }
        [Required]
        public string DestinationBranchWalletGuid { get; set; }
        [Required]
        public string DestinationFundsType { get; set; }
        [Required]
        public string ReferenceId { get; set; }
    }
  
    public class CreateCommerceWithdrawalInput
    {
        public string Amount { get; set; }
        public string SourceCommerceWalletGuid { get; set; }
        public string DestinationBranchWalletGuid { get; set; }
        public string DestinationFundsType { get; set; }
        public string ReferenceId { get; set; } 
    }

    public class CreateCommerceWithdrawalData 
    {
        public CreateCommerceWithdrawalInput Request { get; set; }
    }

    public class CreateCommerceWithdrawalRequestInput
    {
        public string Amount { get; set; }
        public string CurrencyCode { get; set; }
        public string CurrentState { get; set; }
        public string Id { get; set; }
        public DateTime InsertedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateCommerceWithdrawalRequestData
    {
        public CreateCommerceWithdrawalRequestInput CreateCommerceWithdrawalRequest { get; set; }
    }

  


}
