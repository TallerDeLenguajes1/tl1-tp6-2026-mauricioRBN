Console.Write("Ingrese un numero: ");
string entrada = Console.ReadLine();
if(int.TryParse(entrada, out int numero))
{
    Console.Write($"Usted ingreso el numero {numero}");
    if (numero > 0)
    {
        int aux=numero;
        if (numero < 10)
        {
            Console.Write($"\nInvertido: {numero}");
        }
        else
        {
            int inverso=0;
            int resto;
            while (aux>0)
            {
                resto=aux%10;
                aux/=10;
                inverso=inverso*10+resto;
            }
            Console.Write($"\nInvertido:{inverso}");
        }
            
    }
}
else
{
    Console.Write("Usted no ingreso ningún numero");
}