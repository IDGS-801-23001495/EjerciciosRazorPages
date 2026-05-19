using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class IMCModel : PageModel
    {

        //Definir datos
        [BindProperty]
        public string peso { get; set; } = "";
        [BindProperty]
        public string altura { get; set; } = "";
        public double imc;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            double pesoValor = Convert.ToDouble(peso);
            double alturaValor = Convert.ToDouble(altura);
            imc = pesoValor / (alturaValor* alturaValor);

            imc = Math.Round(imc, 2);

            ModelState.Clear();
        }
    }
}
