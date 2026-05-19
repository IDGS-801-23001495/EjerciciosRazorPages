using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class ArregloModel : PageModel
    {
        public int[] ArregloAleatorio { get; set; } = new int[20];
        public int[] ArregloOrdenado { get; set; } = new int[20];
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public string Modas { get; set; } = "";
        public double Mediana { get; set; }
        public bool Procesado { get; set; } = false;

        public void OnGet() { }

        public void OnPost()
        {
            Random rand = new Random();
            Suma = 0;

            //arreglo con numeros aleatorios
            for (int i = 0; i < 20; i++)
            {
                ArregloAleatorio[i] = rand.Next(0, 101);
                Suma += ArregloAleatorio[i];

                ArregloOrdenado[i] = ArregloAleatorio[i];
            }

            Promedio = (double)Suma / 20;
            Promedio = Math.Round(Promedio, 2);

            //arreglo ordenado
            for (int i = 0; i < 20 - 1; i++)
            {
                for (int j = 0; j < 20 - i - 1; j++)
                {
                    if (ArregloOrdenado[j] > ArregloOrdenado[j + 1])
                    {
                        int auxiliar = ArregloOrdenado[j];
                        ArregloOrdenado[j] = ArregloOrdenado[j + 1];
                        ArregloOrdenado[j + 1] = auxiliar;
                    }
                }
            }

            int centro1 = ArregloOrdenado[9];
            int centro2 = ArregloOrdenado[10];
            Mediana = (double)(centro1 + centro2) / 2;

            int maxRepeticiones = 0;

            int[] frecuencias = new int[101];

            for (int i = 0; i < 20; i++)
            {
                int numeroActual = ArregloAleatorio[i];
                frecuencias[numeroActual]++; 

                if (frecuencias[numeroActual] > maxRepeticiones)
                {
                    maxRepeticiones = frecuencias[numeroActual];
                }
            }

            if (maxRepeticiones <= 1)
            {
                Modas = "No hay números repetidos";
            }
            else
            {
                Modas = "";
                for (int i = 0; i < 101; i++)
                {
                    if (frecuencias[i] == maxRepeticiones)
                    {
                        if (Modas != "")
                        {
                            Modas += " y ";
                        }
                        Modas += i.ToString();
                    }
                }
            }

            Procesado = true;
            ModelState.Clear();
        }




    }
}
