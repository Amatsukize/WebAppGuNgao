    using System.Diagnostics;
    using Microsoft.AspNetCore.Mvc;
    using GuNgao.Models;

    namespace GuNgao.Controllers;

    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly MyDbContext _context; // Add a private field for MyDbContext
       


        // Inject DbContext in the constructor along with other dependencies
        public HomeController(ILogger<HomeController> logger, MyDbContext context)
        {
            _logger = logger;
            _context = context; // Initialize the DbContext
            ThreadPostData.Posts = _context.ThreadPosts.ToList();
        }

        
        
        public IActionResult Index()
        {
            
            return View(ThreadPostData.Posts);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Post()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public static class ThreadPostData
{
    public static List<ThreadPost> Posts { get; set; } = new();
}