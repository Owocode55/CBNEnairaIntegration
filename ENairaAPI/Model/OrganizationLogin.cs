using System.ComponentModel.DataAnnotations;

namespace ENairaAPI.Model
{
    public class OrganizationLogin
    {
        public string RefreshToken { get; set; }
        public string Token { get; set; }
    }

    public class OrganizationData
    {
        public OrganizationLogin Login { get; set; }
    }

    public class OrganizationLoginInput 
    {
        [Required]
        public string ClientID { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string MfaCode { get; set; }
        public override string ToString()
        {
            return $"Email :{Email},MfaCode:{MfaCode},ClientID:{ClientID}";
        }
        public static implicit operator OrganizationLoginInputENaira(OrganizationLoginInput dto)
        {
            return new OrganizationLoginInputENaira
            {
               Email = dto.Email, Password = dto.Password, MfaCode = dto.MfaCode
            };
        }
    }

    public class OrganizationLoginInputENaira
    {     
        public string Email { get; set; }   
        public string Password { get; set; }    
        public string MfaCode { get; set; }   
    }

    public class OrganizationLoginRequest
    {
        public OrganizationLoginInput Input { get; set; }

      
    }

    public class OrganizationLoginRequestENaira 
    {
        public OrganizationLoginInputENaira Input { get; set; } 
    }
}
