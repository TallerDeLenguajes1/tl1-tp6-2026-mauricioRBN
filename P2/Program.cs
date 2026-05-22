using System;

namespace Calculadora
{
	class Program{
		static void Main()
		{
			Calculadora miCalculadora =new Calculadora();
			string bandera="0";
			string opcion;
			double a,b;
			while (bandera != "1")
			{
				Console.Write("\nIngrese el primer numero: ");
				a=Convert.ToDouble(Console.ReadLine());
				Console.Write("\nIngrese el segundo numero: ");
				b=Convert.ToDouble(Console.ReadLine());

				Console.WriteLine("Que operacion desea realizar?:\n1-Suman\n2-Restar\n3-Multiplicar\n4-Dividir\n");
				opcion=Console.ReadLine();
				switch (opcion)
				{
					case "1":
						Console.WriteLine($"{a} + {b} = {miCalculadora.Sumar(a,b)}");
						break;
					case "2":
						Console.WriteLine($"{a} - {b} ={miCalculadora.Restar(a,b)}");
						break;
					case "3":
						Console.WriteLine($"{a} * {b} = {miCalculadora.Multiplicar(a,b)}");
						break;						
					case "4":
                        if (b != 0)
                        {
						    Console.WriteLine($"{a} / {b} = {miCalculadora.Dividir(a,b)}");
                        }
                        else
                        {
                            Console.WriteLine("No se puede dividir en 0");
                        }
						break;	
				}
				Console.WriteLine("Desea realizar otra opercaion? OtraTecla-Si / 1-No : ");
				bandera=Console.ReadLine();
			}
		}
	}

}
