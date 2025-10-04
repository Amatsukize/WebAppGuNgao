using System.ComponentModel.DataAnnotations;



namespace GuNgao.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; } = 0;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

    }


    public class OTP
    {
        [Key]
        public int id { get; set; } = 0;
        public string email { get; set; } = string.Empty;
        public string code { get; set; } = string.Empty;
    }
}