


string[] nombres = new string[5];
string[] cedula = new string[5];
int[] membresias = new int[5];                          
double[,] pagos = new double[5, 3];


double[] precios = { 15000, 25000, 40000, 60000, 10000 };
string[] tipos = { "Estandar", "Atleta", "GymRat", "Personalizado", "Estudiante" };

bool salir = false;

void AgregarMiembro()
{
    for (int i = 0; i < nombres.Length; i++)
    {
        if (nombres[i] == null)
        {
            Console.Write("Ingrese el nombre del miembro: ");
            nombres[i] = Console.ReadLine();

            Console.Write("Ingrese la cédula del miembro: ");
            cedula[i] = Console.ReadLine();

            Console.WriteLine("Seleccione el tipo de membresía:");
            for (int m = 0; m < tipos.Length; m++)
                Console.WriteLine($"{m + 1}. {tipos[m]}: {precios[m]}");

            int tipo = int.Parse(Console.ReadLine());
            membresias[i] = tipo - 1;

            Console.WriteLine($"Miembro agregado: {nombres[i]} - {tipos[membresias[i]]}");
            break;
        }
    }
}
    void RegistrarPago()
    {
        Console.Write("Ingrese la cedula del miembro que paga: ");
        string cedulaPago = Console.ReadLine();
        bool encontrado = false;

        for (int i = 0; i < cedula.Length; i++)
        {
            if (cedula[i] == cedulaPago)
            {
                pagos[i, 0] = i;
                pagos[i, 1] = precios[membresias[i]];
                pagos[i, 2] = 1;
                Console.WriteLine($"Pago registrado: {nombres[i]} - {pagos[i, 1]}");
                encontrado = true;
                break;
            }
        }

        if (!encontrado)
            Console.WriteLine("Miembro no encontrado.");
    }

   void MostrarRegistros()
{
    Console.WriteLine("\n Registro de pagos:");
    for (int i = 0; i < nombres.Length; i++)
    {
        if (nombres[i] != null)
        {
            string estado;

            if (pagos[i, 2] == 1)
            {
                estado = "Activo";
            }
            else
            {
                estado = "Pendiente";
            }
            Console.WriteLine($"{i + 1}. {nombres[i]} - {tipos[membresias[i]]} - {pagos[i, 1]} - Estado: {estado}");
        }
    }
}


        do {

            Console.WriteLine("\n-Gimnasio Solidarista");
            Console.WriteLine("1. Agregar miembro");
            Console.WriteLine("2. Registrar pago");
            Console.WriteLine("3. Mostrar registros");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            if (opcion == "1")
            {
                AgregarMiembro();
            }
            else if (opcion == "2")
            {

                RegistrarPago();
            }

            else if (opcion == "3")
            {
                MostrarRegistros();
            }
            else if (opcion == "4")
            {
                salir = true;
                Console.WriteLine("Saliendo del sistema...");
            }
            else
            {
                Console.WriteLine("Opción no válida.");
            }
        } while (!salir);

