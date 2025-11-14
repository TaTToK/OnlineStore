using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OnlineStore.Pages.Account
{
    [Authorize]
    public class ChangePasswordModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
