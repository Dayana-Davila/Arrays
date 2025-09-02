using System;

public class Class1
{
	public Class1()
	{
        //Profesor, le soy sincera, este ejericio no entendí muy bien
        //(tampoco sabía como comenzar) y pedí ayudita a ChatGPT...
        //Pero me puse a entender el código, se lo explico en comentarios

        string[] productos = new string[5]; //Se declara el array, es string porque son nombres de los productos

        for (int i = 0; i < productos.Length; i++) //Tengo entendido que el Length no es necesario, puede ser solo el número 5 y ya, pero el Length es por si se cambia el tamaño del array
        {
            Console.Write($"Ingresa el producto {i + 1}: ");//Es lo mismo que decir: "Ingresa el producto" + (i + 1)
            productos[i] = Console.ReadLine(); //El usuario ingresa el nombre del producto 
        }

        Console.Write("\nEscribe el nombre de un producto a buscar: "); // \n es solo para que haya un espacio
        string buscar = Console.ReadLine();

        bool encontrado = false; //Se declara la variable "encontrado" como falso
        foreach (string producto in productos) //Foreach es un ciclo que recorre por cada elemento del array,en este caso, por cada nombre del producto. Por ejemplo recorre al producto de la posición 0, eso se guarda en "producto" y luego va para la otra posición y asi sucesivamente...
        {
            if (producto.Equals(buscar, StringComparison.OrdinalIgnoreCase)) //En palabras se diría asi: Si el nombre del producto es igual al nombre que el usuario busca... "StringComparison.OrdinalIgnoreCase" es porque con Equals tiene que ser si o si igualito, si el producto es "manzana" y el usuario pone "ManZana" no lo va a reconocer por las mayúsculas, entonces para que no importe las máyusculas se le pone eso  
            {
                encontrado = true; //Si se encuentra el producto, la variable cambia a verdadero
                break; 
            }
        }

        if (encontrado) //Si la variable es verdadera...
            Console.WriteLine("El producto SÍ está en la lista."); //Aparece que si está el producto
        else //Cas contrario (Si es falso)
            Console.WriteLine("El producto NO está en la lista."); //Aparece que no está el producto
    }
}
