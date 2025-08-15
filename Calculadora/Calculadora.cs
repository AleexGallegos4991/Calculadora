using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora
{
    public class Calculadora
    {
        public double Numero1 { get; set; }
        public double Numero2 { get; set; }
        public double Respuesta { get; set; }
        public int Opcion {  get; set; } = 0;
        public Calculadora() { }

        public void Calcular()
        {
            while (Opcion != 5)
            {
                Console.WriteLine("*** Calculadora ***\n" +
                    "Seleccion una opcion:\n" +
                    "1. SUMA\n" +
                    "2. RESTA\n" +
                    "3. MULTIPLICACION\n" +
                    "4. DIVISION\n" +
                    "5. SALIR");
                Console.Write("Opcion: ");
                Opcion = int.Parse(Console.ReadLine());

                switch (Opcion)
                {
                    case 1:
                        suma();
                        break;
                    case 2:
                        resta();
                        break;
                    case 3:
                        multiplicacion();
                        break;
                    case 4:
                        division();
                        break;
                    case 5:
                        Console.WriteLine("Gracias por utilizar la calculadora!!!\n");
                        break;
                    default:
                        Console.WriteLine("Error: Introduce una opcion correcta!\n");
                        break;
                }
            }
        }
        public void suma()
        {
            Console.Write("Introduce un numero: ");
            Numero1 = double.Parse(Console.ReadLine());
            Console.Write("Introduce otro numero: ");
            Numero2 = double.Parse(Console.ReadLine());
            Respuesta = Numero1 + Numero2;
            Console.WriteLine($"La suma de {Numero1} y {Numero2} es: {Respuesta}\n");
        }
        public void resta()
        {
            Console.Write("Introduce un numero: ");
            Numero1 = double.Parse(Console.ReadLine());
            Console.Write("Introduce otro numero: ");
            Numero2 = double.Parse(Console.ReadLine());
            Respuesta = Numero1 - Numero2;
            Console.WriteLine($"La resta de {Numero1} y {Numero2} es: {Respuesta}\n");
        }
        public void multiplicacion()
        {
            Console.Write("Introduce un numero: ");
            Numero1 = double.Parse(Console.ReadLine());
            Console.Write("Introduce otro numero: ");
            Numero2 = double.Parse(Console.ReadLine());
            Respuesta = Numero1 * Numero2;
            Console.WriteLine($"La multiplicacion de {Numero1} y {Numero2} es: {Respuesta}\n");
        }
        public void division()
        {
            Console.Write("Introduce un numero: ");
            Numero1 = double.Parse(Console.ReadLine());
            Console.Write("Introduce otro numero: ");
            Numero2 = double.Parse(Console.ReadLine());
            Respuesta = Numero1 / Numero2;
            Console.WriteLine($"La divusion de {Numero1} y {Numero2} es: {Respuesta}\n");
        }
    }
}
