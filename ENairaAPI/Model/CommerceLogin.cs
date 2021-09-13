using System.ComponentModel.DataAnnotations;

namespace ENairaAPI.Model
{
    public class WalletHolderLogin
    {
        public string Alias { get; set; }  
        public string Token { get; set; }
    }

    public class CommerceLoginData
    {
        public WalletHolderLogin WalletHolderLogin { get; set; }
    }

    public class LoginInput
    {
        [Required]
        public string ClientID { get; set; } 
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public override string ToString()
        {
            return $"Email :{Email},ClientID:{ClientID}";
        }
        public static implicit operator LoginInputENaira(LoginInput dto)
        {
            return new LoginInputENaira
            {
                Email = dto.Email,
                Password = dto.Password
            };
        }
    }

    public class LoginInputENaira
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }


    public class LoginRequest
    {
        public LoginInput Input { get; set; } 
    }

    public class LoginRequestENaira 
    {
        public LoginInputENaira Input { get; set; }
    }
}
