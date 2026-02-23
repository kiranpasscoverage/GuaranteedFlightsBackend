namespace Domain.DTO.User
{
    public class LoginInputDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool keepMeSignIn { get; set; }  
    }
}
