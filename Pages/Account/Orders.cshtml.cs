using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OnlineStore.Pages.Account
{
    [Authorize]
    public class OrdersModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
