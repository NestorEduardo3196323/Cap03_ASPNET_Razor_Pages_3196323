using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cap03_ASPNET_Razor_Pages_3196323.Pages
{
    public class OficinasModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int id { get; set; }

        public void OnGet()
        {
            if (id == 0)
            {
                id = 1;
            }
        }
    }
}