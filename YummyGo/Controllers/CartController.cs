using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using YummyGo.Data;
using System.Security.Claims;
using YummyGo.Models;


namespace YummyGo.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CartController : Controller

    {
        private readonly AppDbContext _context;
        public CartController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int menuItemId)
        
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var menuItem = _context.MenuItems.FirstOrDefault(m => m.Id == menuItemId);
            if (menuItem == null || !menuItem.IsAvailable)
            {
                return NotFound();
            }
            var cartItem = _context.CartItems.FirstOrDefault(c => c.UserId == userId && c.MenuItemId == menuItemId);
            if (cartItem != null && cartItem.Quantity < 10)
            {
                cartItem.Quantity++;
                _context.SaveChanges();
            }
            else if(cartItem == null)
            {
                var newCartItem = new CartItem
                {
                    UserId = userId,
                    MenuItemId = menuItemId,
                    Quantity = 1
                };
                _context.CartItems.Add(newCartItem);
                _context.SaveChanges();
            }
            return RedirectToAction("Details", "Restaurants", new { id = menuItem.RestaurantId });
        }
    }
}
