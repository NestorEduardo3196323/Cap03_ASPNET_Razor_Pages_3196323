using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cap03_ASPNET_Razor_Pages_3196323.Pages
{
    public class ClientesModel : PageModel
    {
        public string NombreVisitante { get; set; } = string.Empty;
        public string[] Clientes { get; set; } = Array.Empty<string>();

        public void OnGet()
        {
            NombreVisitante = "Nestor";
            Clientes = new string[]
            {
                "Ana García",
                "Carlos López",
                "María Fernández",
                "Juan Martínez",
                "Laura Sánchez"
            };
        }
    }
}