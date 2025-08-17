using System.ComponentModel.DataAnnotations;

namespace BookStore.API.Models
{
    public class SignInModel
    {
        [EmailAddress]
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
