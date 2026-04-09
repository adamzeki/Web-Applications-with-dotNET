using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using static List_12.Pages.Store.CheckoutModel;

namespace List_12.Pages.Store
{
    [Authorize]
    public class OrderConfirmationModel : PageModel
    {
        public OrderInputModel OrderDetails { get; set; }
        public string TotalPaid { get; set; }

        public IActionResult OnGet()
        {
            if (TempData["OrderDetails"] is string json)
            {
                OrderDetails = JsonSerializer.Deserialize<OrderInputModel>(json);
                TotalPaid = TempData["OrderTotal"] as string;
                return Page();
            }
            else
            {
                // if somebody gets here manually without an order
                return RedirectToPage("Index");
            }
        }
    }
}