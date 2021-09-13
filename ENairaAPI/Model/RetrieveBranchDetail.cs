using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ENairaAPI.Model
{
    public class RetrieveBranchDetailRequest
    {
        public string Guid { get; set; }
    }

    public class BranchWallet
    {
        public string Balance { get; set; }
        public string Guid { get; set; }
    }

    public class RetrieveBranchDetail
    {
        public string BranchName { get; set; }
        public BranchWallet BranchWallet { get; set; }
    }

    public class RetrieveBranchDetailData
    {
        public List<RetrieveBranchDetail> RetrieveBranchDetails { get; set; }
    }

    public class RetrieveBranchRequest
    {
        [Required]
        public string ClientID { get; set; }
        [Required]
        public string BranchID { get; set; }
        [Required]
        public string OrganisationToken { get; set; }
    }
}
