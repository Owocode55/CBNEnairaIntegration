using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Model
{
    public class CreateCommerceDepositInputWithToken
    {
        [Required]
        public string ClientID { get; set; }
        [Required]
        public string OrganisationToken { get; set; }
        [Required]
        public string Amount { get; set; }
        [Required]
        public string SourceBranchWalletGuid { get; set; }
        [Required]
        public string SourceFundsType { get; set; }
        [Required]
        public string DestinationCommerceWalletGuid { get; set; }
        [Required]
        public string ReferenceId { get; set; }
    }

    public class CreateCommerceDepositInput
    {
        public string Amount { get; set; }
        public string SourceBranchWalletGuid { get; set; }
        public string SourceFundsType { get; set; }
        public string DestinationCommerceWalletGuid { get; set; }
        public string ReferenceId { get; set; }
    }

    public class CreateCommerceDepositData 
    {
        public CreateCommerceDepositInput Request { get; set; }
    }

    public class CreateCommerceDepositRequestInput   
    {
        public string amount { get; set; }
        public string currencyCode { get; set; }
        public string currentState { get; set; }
        public string id { get; set; }
    }

    public class CreateCommerceDepositRequestData
    {
        public CreateCommerceDepositRequestInput CreateCommerceDepositRequest { get; set; } 
    }

    
}
