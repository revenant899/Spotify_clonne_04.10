using System.ComponentModel.DataAnnotations;

namespace spr421_spotify_clone.BLL.Dtos.Auth
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Поле 'Username' є обов'язковим")]
        public required string Username { get; set; }
        [Required(ErrorMessage = "Поле 'Email' є обов'язковим")]
        public required string Email { get; set; }
        [Required(ErrorMessage = "Поле 'Password' є обов'язковим")]
        public required string Password { get; set; }
        [Required(ErrorMessage = "Поле 'ConfirmPassword' є обов'язковим")]
        public required string ConfirmPassword { get; set; }
    }
}
