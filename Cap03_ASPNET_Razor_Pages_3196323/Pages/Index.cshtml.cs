using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cap03_ASPNET_Razor_Pages_3196323.Pages
{
    public class IndexModel : PageModel
    {
        public string NombreVisitante { get; set; } = string.Empty;

        public void OnGet()
        {
            NombreVisitante = "Nestor";
        }
    }
}