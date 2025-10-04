using Microsoft.AspNetCore.Mvc;
using GuNgao.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace GuNgao.Controllers;

[Route("thread")]
public class ThreadController : Controller
{
    private readonly ILogger<ThreadController> _logger;

    public ThreadController(ILogger<ThreadController> logger)
    {
        _logger = logger;
    }

    
    [HttpGet("{id:int}")]
    [Authorize]
    public IActionResult Thread(int id)
    {
        // Check the ID against the Posts list
        if (id < 1 || id > ThreadPostData.Posts.Count)
        {
            return NotFound(); // ID is out of range
        }

        var post = ThreadPostData.Posts[id - 1]; // Retrieve the specific post
        return View(post); // Pass the post to the view
    }
    // dsfgfh
    
}
