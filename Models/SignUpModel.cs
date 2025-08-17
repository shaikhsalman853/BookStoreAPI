using System.ComponentModel.DataAnnotations;

namespace BookStore.API.Models
{
    public class SignUpModel
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        [EmailAddress]
        public required string Email { get; set; }
        [Compare("ConfirmPassword")]
        public required string Password { get; set; }
        public required string ConfirmPassword { get; set; }
    }
}
