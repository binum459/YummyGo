using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YummyGo.Data;
using YummyGo.Models;
/* This is the AccountController for handling user authentication this page 
 * is for logging in,sendotp , verifyotp , logout, accessdenied */
namespace YummyGo.Controllers
{
    public class AccountController : Controller
    {
        private const string TestOTP = "123456";
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendOtp(string mobileNumber)
        {
            if (string.IsNullOrEmpty(mobileNumber) || mobileNumber.Length != 10 || !mobileNumber.All(char.IsDigit))
            {
                ModelState.AddModelError(string.Empty, "Please enter a valid 10-digit mobile number.");
                return View("Login");
            }
            // Here you would typically send the OTP to the user's mobile number.
            // For this example, we will just display the OTP on the screen.
            ViewBag.OTP = TestOTP;
            ViewBag.MobileNumber = mobileNumber;
            return View("Login");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]//after recieving and verifying the OTP from the user the next action is to login according to thier roles
        public async Task<IActionResult> VerifyOtp(string mobileNumber, string otp)
        {
            if (otp != TestOTP)
            {
                ModelState.AddModelError(string.Empty, "Invalid OTP.");
                ViewBag.OTP = TestOTP; //keep the OTP in ViewBag to display it again
                ViewBag.MobileNumber = mobileNumber;//keep the mobile number in ViewBag to display it again
                return View("Login");//since the OTP is invalid, return to the login view with an error message

            }
            // Check if the user exists in the database or create a new user if not
            var user = _context.Users.FirstOrDefault(u => u.MobileNumber == mobileNumber);
            if (user == null)
            {
                user = new User { MobileNumber = mobileNumber };
                _context.Users.Add(user);
                _context.SaveChanges();
            }
                // Log in: create the cookie with Id, Name and Role
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name ?? user.MobileNumber),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            // send to each role after successful login
            return user.Role switch
            {
                "Admin" => RedirectToAction("Index", "Admin"),
                "RestaurantOwner" => RedirectToAction("Index", "Restaurant"),
                "DeliveryRider" => RedirectToAction("Index", "Delivery"),
                "Customer" => RedirectToAction("Index", "Home"),
                _ => RedirectToAction("Login")
            };

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

    }
}
