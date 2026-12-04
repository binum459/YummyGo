using Microsoft.AspNetCore.Mvc;
using YummyGo.Data;
using Microsoft.EntityFrameworkCore;

namespace YummyGo.Controllers
{
    public class RestaurantsController : Controller
    {
        private readonly AppDbContext _context;

        public RestaurantsController(AppDbContext context)
        {
            _context = context;
        }
        public  IActionResult Details(int id)
        {
            var restaurant = _context.Restaurants.FirstOrDefault(r => r.Id == id && r.IsApproved);
            if (restaurant == null)
            {
                return NotFound();
            }
            var menuItems = _context.MenuItems.Where(m=>m.RestaurantId == id).OrderBy(m => m.Category).ToList();
            ViewBag.MenuItems = menuItems;
            return View(restaurant);
        }
    }
}
