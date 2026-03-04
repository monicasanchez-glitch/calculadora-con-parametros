using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("ingresa un numero: ");
                double num1 = double.Parse(Console.ReadLine());
                Console.WriteLine("ingresa otro numeor: ");
                double num2 = double.Parse(Console.ReadLine());

                Console.WriteLine("ingrese la opcion a realizar");
                Console.WriteLine(" 1) Sumar");
                Console.WriteLine(" 2) Restar");
                Console.WriteLine(" 3) Multiplicar");
                Console.WriteLine(" 4) Dividir");
                Console.WriteLine(" 5) salir...");

                int opcion = int.Parse(Console.ReadLine());

                double resultado = Calcular(num1, num2, opcion);
                Console.WriteLine("El resultado es: " + resultado);

            }
            static double Calcular(double num1, double num2, int opcion)
            {
                double resultado = 0;
                {
                    switch (opcion)
                    {

                        case 1:
                            resultado = num1 + num2;

                            break;
                        case 2:
                            resultado = num1 - num2;
                            break;
                        case 3:
                            resultado = num1 * num2;
                            break;
                        case 4:
                            resultado = num1 / num2;

                            break;
                    } 
                        return resultado;
                }

            }
        }
    }
  