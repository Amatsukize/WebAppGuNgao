using System;
using System.Collections.Generic; 
    namespace GuNgao.Models
    {
    
        public class ThreadPost
        {
            public int Id { get; set; }

            public string Url { get; set; } = string.Empty;
            public string ImageUrl { get; set; } = string.Empty;
            public string Date { get; set; } = string.Empty;
            public string Tag { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string Requirement { get; set; } = string.Empty;
            public List<Comment> Comments { get; set; } = new List<Comment>();
        }
    }
