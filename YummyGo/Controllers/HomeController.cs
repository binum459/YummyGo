using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using YummyGo.Models;
using YummyGo.Data;
using Microsoft.EntityFrameworkCore;


namespace YummyGo.Controllers
{
    public class HomeController : Controller
    {
         
        
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var restaurants = _context.Restaurants.Where(r => r.IsApproved).ToList();
            return View(restaurants);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
