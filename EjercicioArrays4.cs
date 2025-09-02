using System;

public class Class1
{
	public Class1()
	{
        string [] x = new string[6];

        for (int i = 0; i < 6; i++)
        {
            Console.Write("Ingresa el nombre" + (i + 1));
            x [i] = Console.ReadLine();
        }

        Console.WriteLine("Los nombres al revés son:");
        for (int i = 6; i >= 0; i--) 
        {
            Console.WriteLine(nombres[i]);
        }
}
