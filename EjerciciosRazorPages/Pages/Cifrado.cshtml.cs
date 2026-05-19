using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class CifradoModel : PageModel
    {
        [BindProperty]
        public string Mensaje { get; set; } = "";

        [BindProperty]
        public int Desplazamiento { get; set; }

        [BindProperty]
        public string Accion { get; set; } = "cifrar"; 

        public string Resultado { get; set; } = "";

        private readonly string alfabeto = "ABCDEFGHIJKLMOPQRSTUVXYZ";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            string mensajeProcesar = Mensaje.ToUpper();
            string textoFinal = "";
            int N = alfabeto.Length; 

            int shift = Desplazamiento;
            if (Accion == "decifrar")
            {
                shift = N - (Desplazamiento % N);
            }

            foreach (char letra in mensajeProcesar)
            {
                int indiceActual = alfabeto.IndexOf(letra);

                if (indiceActual != -1)
                {
                    int nuevoIndice = (indiceActual + shift) % N;
                    textoFinal += alfabeto[nuevoIndice];
                }
                else
                {
                    textoFinal += letra;
                }
            }

            Resultado = textoFinal;

            ModelState.Clear();
        }

    }
}
