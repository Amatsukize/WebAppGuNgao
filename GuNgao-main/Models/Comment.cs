 
namespace GuNgao.Models;
public class Comment
    {
        public int Id { get; set; }
        public User User { get; set; } = new User();
        public string Text { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public int Like { get; set; } = 0;
        public int Dislike { get; set; } = 0;
    }
