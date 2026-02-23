using System.ComponentModel.DataAnnotations;

namespace Domain.DTO.User
{
    public class AddUserDTO
    {

        [Required(ErrorMessage = "The 'UserName' field is required.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "The 'EmailId' field is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string EmailId { get; set; }

        [Required(ErrorMessage = "The 'FirstName' field is required.")]
        public string FirstName { get; set; }

        public string ? LastName { get; set; }
        public string ?MobileNumber { get; set; }
        [Required]

        public string Telephone { get; set; }

        [Required(ErrorMessage = "The 'Gender' field is required.")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "The 'Password' field is required.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*\W).{8,}$",
        ErrorMessage = "Password must be at least 8 characters long and contain at least one lowercase letter, one uppercase letter, one digit, and one special character.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "The 'DateOfBirth' field is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        public DateTime DateOfBirth { get; set; }

        public string RoleName { get; set; }

       
    }
}
