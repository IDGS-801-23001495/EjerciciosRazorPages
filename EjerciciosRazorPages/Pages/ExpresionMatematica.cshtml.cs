using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class ExpresionMatematicaModel : PageModel
    {
        [BindProperty]
        public double a { get; set; }
        [BindProperty]
        public double b { get; set; }
        [BindProperty]
        public double x { get; set; }
        [BindProperty]
        public double y { get; set; }
        [BindProperty]
        public int n { get; set; }

        public double Resultado { get; set; }
        public bool Procesado { get; set; } = false;

        public void OnGet() 
        {
        }

        public void OnPost()
        {
            double sumatoria = 0;

            for (int k = 0; k <= n; k++)
            {
                double combinacion = Factorial(n) / (Factorial(k) * Factorial(n - k));

                double parteA = Math.Pow(a * x, n - k);

                double parteB = Math.Pow(b * y, k);

                sumatoria += combinacion * parteA * parteB;
            }

            Resultado = Math.Round(sumatoria, 4); 
            Procesado = true;

            ModelState.Clear();
        }

        private double Factorial(int numero)
        {
            if (numero <= 1) return 1;

            double resultado = 1;
            for (int i = 2; i <= numero; i++)
            {
                resultado *= i;
            }
            return resultado;
        }


    }
}
