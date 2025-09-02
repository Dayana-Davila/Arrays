using System;

public class Class1
{
	public Class1()
	{
        int[] n = new int[8];

        for (int i = 0; i < 8; i++)
        {
            Console.Write("Ingresa el número" (i + 1));
            n [i] = Convert.ToInt32(Console.ReadLine());
        }

        int mayor = n [0];
        int menor = n [0];

        for (int i = 1; i < 8; i++)
        {
            if (numeros[i] > mayor)
                mayor = n [i];
            if (numeros[i] < menor)
                menor = n [i];
        }

        Console.WriteLine("El número mayor es:" + mayor));
        Console.WriteLine("El número menor es:" + menor));
    }
}
