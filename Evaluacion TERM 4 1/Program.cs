using System;

class Program
{
    static void Main()
    {
        string userCorrecto = "admin";
        string passCorrecta = "1234";
        int intentos = 3;

        while (intentos > 0)
        {
            Console.Write("Usuario: ");
            string user = Console.ReadLine();

            Console.Write("Contraseña: ");
            string pass = Console.ReadLine();

            if (user == userCorrecto && pass == passCorrecta)
            {
                Console.WriteLine("Acceso Permitido");
                break;
            }
            else
            {
                intentos--;
                Console.WriteLine("Incorrecto. Te quedan " + intentos + " intentos");
            }
        }

        if (intentos == 0)
        {
            Console.WriteLine("Acceso No Permitido");
        }
    }
}