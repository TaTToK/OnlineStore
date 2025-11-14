using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OnlineStore.Pages.Shop
{
    public class ProductModel : PageModel
    {
        public int Id { get; set; }

        public void OnGet(int id)
        {
            Id = id;
        }
    }
}
