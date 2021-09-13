using System.ComponentModel.DataAnnotations;

namespace ENairaAPI.Model
{
    public class GetEmployeeDetails
    {
        public string BranchGuid { get; set; }
    }

    public class GetEmployeeDetailData
    {
        public GetEmployeeDetails GetEmployeeDetails { get; set; }
    }

    public class GetEmployeeDetailInput 
    {
        public string Guid { get; set; }
    }

    public class GetEmployeeDetailRequest
    {
        public GetEmployeeDetailInput Input { get; set; }
    }

    public class GetEmployeeRequest
    {
        [Required]
        public string ClientID { get; set; }
        [Required]
        public string EmployeeID { get; set; }
        [Required]
        public string OrganisationToken { get; set; } 
    }

}
