using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // para leer la cantidad de personas
        int cantidad = LeerEntero("Ingrese la cantidad de personas: ", 1);

        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\nPersona {i + 1}");

            Console.Write("Ingrese el nombre: ");
            string nombre = Console.ReadLine();
            nombres.Add(nombre);

            // Función para leer edad (mínimo 0)
            int edad = LeerEntero("Ingrese la edad: ", 0);
            edades.Add(edad);
        }

        // Caso especial: solo una persona
        if (cantidad == 1)
        {
            Console.WriteLine($"\nNombre: {nombres[0]}");
            Console.WriteLine(EsMayorDeEdad(edades[0]) ? "Es mayor de edad." : "Es menor de edad.");
        }
        else
        {
            // Procedimiento para mostrar listas
            Console.WriteLine("\n Lista general:");
            MostrarLista(nombres, edades);

            Console.WriteLine("\n Mayores de edad:");
            for (int i = 0; i < nombres.Count; i++)
            {
                if (EsMayorDeEdad(edades[i]))
                    Console.WriteLine($"Nombre: {nombres[i]} - Edad: {edades[i]}");
            }

            Console.WriteLine("\n Menores de edad:");
            for (int i = 0; i < nombres.Count; i++)
            {
                if (!EsMayorDeEdad(edades[i]))
                    Console.WriteLine($"Nombre: {nombres[i]} - Edad: {edades[i]}");
            }
        }
    }

    // 1: determina si es mayor de edad
    static bool EsMayorDeEdad(int edad)
    {
        return edad >= 18;
    }

    // 2: lee un entero con validación de mínimo
    static int LeerEntero(string mensaje, int minimo)
    {
        int numero;
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out numero))
            {
                if (numero >= minimo)
                    return numero;
                else
                    Console.WriteLine($"⚠ Debe ingresar un número mayor o igual a {minimo}.");
            }
            else
            {
                Console.WriteLine("⚠ Entrada no válida. Ingrese un número entero.");
            }
        }
    }

    // pro: muestra listas de nombres y edades
    static void MostrarLista(List<string> nombres, List<int> edades)
    {
        for (int i = 0; i < nombres.Count; i++)
        {
            Console.WriteLine($"Nombre: {nombres[i]} - Edad: {edades[i]}");
        }
    }
}