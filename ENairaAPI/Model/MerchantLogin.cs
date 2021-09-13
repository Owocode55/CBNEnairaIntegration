using System.ComponentModel.DataAnnotations;

namespace ENairaAPI.Model
{
    public class MerchantLogin
    {
        public string Alias { get; set; }
        public bool NeedsPasswordReset { get; set; }
        public string Token { get; set; }
    }

    public class MerchantData 
    {
        public MerchantLogin Login { get; set; }
    }


    public class MerchantLoginInput
    {
        [Required]
        public string ClientID { get; set; }
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        public override string ToString()
        {
            return $"Username :{Username},ClientID:{ClientID}";
        }
        public static implicit operator MerchantLoginInputENaira(MerchantLoginInput dto)
        {
            return new MerchantLoginInputENaira
            {
                Username = dto.Username,
                Password = dto.Password
            };
        }
    }

    public class MerchantLoginInputENaira
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class MerchantLoginRequest 
    {
        public MerchantLoginInput Input { get; set; }
    }

    public class MerchantLoginRequestENaira
    {
        public MerchantLoginInputENaira Input { get; set; }
    }
}
