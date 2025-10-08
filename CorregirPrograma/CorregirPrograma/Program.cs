using System;

class Program
{ // aqui falta abrir con llave
    static void Main()
    {
        string[] catalogo = { "A", "B", "C", "D", "E" }; // aqui faltaba un punto y coma y la llave
        double[] precios = { 10.0, 15.0, 20.0, 25.0, 30.0 };
        int[,] registros = new int[50, 3];
        int contador = 0;
        int opcion = 0;
        do
        {
            Console.WriteLine("\n1. Registrar evento");
            Console.WriteLine("2. Mostrar registros");
            Console.WriteLine("3. Salir");
            opcion = Convert.ToInt32(Console.ReadLine()); // estaba escrtio con l en vez de I mayuscula
                                                          // en esta linea elimine varias llaves que estaban dando errores
            switch (opcion)
            { // aqui faltaba abrir con llave



                case 1:
                    RegistrarEvento(registros, catalogo, precios, contador);
                    break;

                case 2:
                    MostrarRegistros(registros, catalogo, contador); // case 2 estaba fuera del switch
                    break;

                case 3:
                    CalcularTotal(registros, precios, contador); // 
                    break;



            }



        } while (opcion != 4);
    }

    // Función para registrar evento
    static void RegistrarEvento(int[,] matriz, string[] catalogo, double[] precios, int contador) // aqui habia que quitarle el ref al contador
    {
        string codigo;
        int pos = -1;

        // Validación con do-while 
        do
        {
            Console.Write("Ingrese código (ej: A, B, C...): ");
            codigo = Console.ReadLine();
            pos = -1;
            for (int i = 0; i < catalogo.Length; i++) // Corrección de rango
            {
                if (catalogo[i] == codigo)
                {
                    pos = i;
                    break;
                }
            }
            if (pos == -1)
                Console.WriteLine("Código no encontrado. Intente de nuevo.");
        } while (pos == -1);

        Console.Write("Cantidad: ");
        double cantidad = Convert.ToDouble(Console.ReadLine());

        matriz[contador, 0] = pos;
        matriz[contador, 1] = (int)cantidad;
        matriz[contador, 2] = 1; // activo
        contador++;
    }

    // Función para los registros
    static void MostrarRegistros(int[,] matriz, string[] catalogo, int contador)
    {
        Console.WriteLine("\n--- Registro de eventos ---");
        for (int i = 0; i < contador; i++)
        {
            string estado;
            if (matriz[i, 2] == 1)
            {
                estado = "Activo";
            }
            else
            {
                estado = "Pendiente";
            }

            Console.WriteLine("Ítem: " + catalogo[matriz[i, 0]] +
                              ", Cantidad: " + matriz[i, 1] +
                              ", Estado: " + estado);
        }
    }

    // calcular total
    static void CalcularTotal(int[,] matriz, double[] precios, int contador)
    {
        double total = 0;
        for (int i = 0; i < contador; i++)
        {
            int pos = matriz[i, 0]; // 
            int cantidad = matriz[i, 1];
            total += precios[pos] * cantidad; 
        }
        Console.WriteLine($"Total de todos los registros: {total}");
    }
}



   