using System;

public class Class1
{
	public Class1()
	{
        int[] x = new int[5];
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Ingrese calificación" + (i + 1));
            x [i] = Convert.ToInt(Console.ReadLine());
        }
        Console.WriteLine("Las calificaciones son:");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Estudiante " + (i + 1) + ": " + calificaciones[i]);
        }


    }
}
