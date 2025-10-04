using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GuNgao.Models;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;


using System.Linq;
using System;
using System.Net;
using System.Net.Mail; 
 
using Npgsql.EntityFrameworkCore.PostgreSQL;


namespace GuNgao.Controllers;

public class AuthenController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly MyDbContext _context;
    private static readonly HttpClient client = new HttpClient();

    public AuthenController(ILogger<HomeController> logger,MyDbContext context)
    {
        _logger = logger;
        _context = context;
    }
    
  

    public async Task<IActionResult> Login(string email, string password)
    {
        Console.WriteLine($"Email: {email}, Password: {password}"); 
        var user = _context.Users.Where(u => ( u.Username == email || u.Email == email) && u.Password == password).FirstOrDefault();
        if (user != null)
        {
            Console.WriteLine("User found!");
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Username),
            };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index","Home");
        }
        ModelState.AddModelError("", "Invalid email or password.");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home"); 
    }

    public IActionResult ForgotPassword()
    {
        return View();
    }

       public IActionResult ResetPassword()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult Register(User user, string confirm_password, string verification_code)
    {
    
        var userOTP = _context.OTPs.Where(u => u.email == user.Email).FirstOrDefault();
        if (user.Password == confirm_password && userOTP != null && userOTP.code == verification_code)
        {        
            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Profile", new { id = user.Id }); 
        }

        ModelState.AddModelError("", "Passwords do not match."); 
        return Json(new { message = $"Incorrect Password or OTP code" });
    }

    
    public IActionResult Profile(int id)
    {
        var user = _context.Users.Find(id); // ค้นหาผู้ใช้จาก ID
        if (user == null)
        {
            return NotFound(); // หากไม่พบผู้ใช้ แสดงข้อผิดพลาด
        }
       

        ViewBag.User = user; // เก็บข้อมูลผู้ใช้เพื่อใช้ใน View
        return View();
    }

    

    [HttpPost]
    public IActionResult UpdateUsername(int id, string username)
    {
        var user = _context.Users.Find(id);
        if (user != null)
        {
            user.Username = username; // ตั้งชื่อผู้ใช้ใหม่
            _context.SaveChanges(); // บันทึกการเปลี่ยนแปลงในฐานข้อมูล
        }
        return RedirectToAction("Index","Home"); // ส่งกลับไปที่หน้าผู้ใช้ที่อัพเดต
    }

   
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }


[HttpPost]
public IActionResult SendOtp([FromBody] EmailDTO EmailRequest)
{
    if (string.IsNullOrWhiteSpace(EmailRequest.Email))
    {
        return Json(new { message = "Email is required." });
    }

    int otp = new Random().Next(100000, 999999);
    string senderEmail = "resend"; // อีเมลที่ส่ง
    string senderPassword = "re_JAiHsR2b_GFkVNbrQXwStSogV8SMLUh2L"; // รหัสผ่านของอีเมล
    string recipientEmail = EmailRequest.Email; // อีเมลที่รับ
    string subject = $"Your OTP Code is {otp}";
    
    // สร้างเนื้อหา HTML สำหรับอีเมล
string body = $@"
<html lang='en'>
    <body style='margin: 0; padding: 0; font-family: Arial, sans-serif; background-color: white; text-align: center; display:flex; justify-content: center; align-items: center;'>
        <div style='display: flex; justify-content: center; align-items: center; width: 100vw; height: 100vh;'>
            <div style='background-color: black; padding: 40px; border-radius: 24px; width: 460px; border: 1px solid rgba(255, 255, 255, 0.08); backdrop-filter: blur(20px); box-shadow: 0 4px 24px -8px rgba(0, 0, 0, 0.3); text-align: center; position: relative;'>
                <h1 style='font-size: 32px; font-weight: 700; margin-bottom: 24px; color: rgba(255, 255, 255, 0.95);'>Your OTP</h1>
                <div style='text-align: center; margin-bottom: 32px;'>
                    <p style='color: rgba(255, 255, 255, 0.95); font-size: 18px; margin-bottom: 16px;'>Hey,</p>
                    <p style='color: rgba(255, 255, 255, 0.7); font-size: 15px; line-height: 1.5; margin-bottom: 16px;'>
                        Thank you for using our service. Use the following OTP to complete your procedure for verification.
                    </p>
                    <p style='color: rgba(255, 255, 255, 0.7); font-size: 15px; line-height: 1.5;'>
                        OTP is valid  <span style='color: rgba(255, 255, 255, 0.95); font-weight: 600;'>forever</span>. Do not share this code with others, including our employees.
                    </p>
                </div>
                <p style='color: #c2f732; font-size: 24px; font-weight: 600; text-align: center;'>
                    <strong>{otp}</strong>
                </p>
                <div style='color: rgba(255, 255, 255, 0.6); font-size: 14px; line-height: 1.5;'>
                    Need help? Ask at <a href='mailto:gu-ngao@gmail.com' style='color: #c2f732; text-decoration: none; transition: opacity 0.3s ease;'>archisketch@gmail.com</a> or visit our
                    <a href='#' style='color: #c2f732; text-decoration: none; transition: opacity 0.3s ease;'>Help Center</a>
                </div>
            </div>
        </div>
    </body>
</html>";


    try
    {
        using (var smtpClient = new SmtpClient("smtp.resend.com", 587))
        {
            smtpClient.Credentials = new NetworkCredential(senderEmail, senderPassword);
            smtpClient.EnableSsl = true;

            var existingOtp = _context.OTPs.FirstOrDefault(o => o.email == recipientEmail);
            if (existingOtp != null)
            {
                _context.OTPs.Remove(existingOtp);
                _context.SaveChanges();
            }

            var otpData = new OTP
            {
                email = recipientEmail,
                code = otp.ToString()
            };

            // สร้างข้อความอีเมล
            var mailMessage = new MailMessage
            {
                From = new MailAddress("no-reply@gu-ngao.online"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
            };
            mailMessage.To.Add(recipientEmail);

            // ส่งอีเมล
            smtpClient.Send(mailMessage);
            _context.OTPs.Add(otpData);
            _context.SaveChanges();

            return Json(new { message = "OTP sent successfully!" });
        }
    }
    catch (Exception ex)
    {
        return Json(new { message = $"Unable to send OTP: {ex.Message} " });
    }
}
   public class EmailDTO
    {
        public string Email { get; set; } = string.Empty;
    } 
    
}


