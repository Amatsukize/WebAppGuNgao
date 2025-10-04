using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GuNgao.Models;

namespace GuNgao.Controllers;

public class UserController : Controller
{
    
    private readonly ILogger<HomeController> _logger;

    public UserController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }
    public IActionResult index(string fname)
    {
        return View();
    }
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

}