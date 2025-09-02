using System;

    public Class1()
    {
        static void Main()
        {
            int[] y = new int[10];
            int suma = 0;

            for (int i = 0; i < 10; i++)
            {
                Console.Write("Ingresa la edad" + (i + 1));
                y[i] = Convert.ToInt32(Console.ReadLine());
                suma += y[i];
            }

            double promedio = suma / (double)10;
            Console.WriteLine("El promedio de edades es:" + promedio);
        }
    }
