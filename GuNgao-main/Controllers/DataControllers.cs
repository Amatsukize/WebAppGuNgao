using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GuNgao.Models;
using Microsoft.EntityFrameworkCore;


namespace GuNgao.Controllers // Example namespace for your DbContext
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } 
        public DbSet<ThreadPost> ThreadPosts { get; set; }
        public DbSet<OTP> OTPs { get; set; }
    }
}


