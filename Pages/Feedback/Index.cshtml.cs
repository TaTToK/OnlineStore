using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OnlineStore.Pages.Feedback
{
    [Authorize]
    public class FeedbackIndexModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
