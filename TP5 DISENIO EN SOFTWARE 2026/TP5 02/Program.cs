namespace TP5_02
{
    internal class Program
    {
        
    // Estructura Alumno
    public struct Alumnos
        {
            public string nombre;
            public int nota1;
            public int nota2;
            public int nota3;
        }

        // Función que muestra nombre y promedio
        static void MostrarPromedios(Alumnos[] lista)
        {
            Console.WriteLine("\nPROMEDIOS");

            for (int i = 0; i < lista.Length; i++)
            {
                // Calculamos el promedio
                double promedio =
                    (lista[i].nota1 +
                     lista[i].nota2 +
                     lista[i].nota3) / 3.0;

                // Mostramos resultados
                Console.WriteLine(
                    $"Alumno: {lista[i].nombre} - Promedio: {promedio:F2}");
            }
        }

        static void Main()
        {
            // Creamos el array para 10 alumnos
            Alumnos[] lista = new Alumnos[10];

            // Carga de datos
            for (int i = 0; i < lista.Length; i++)
            {
                Console.WriteLine($"\nAlumno {i + 1}");

                Console.Write("Nombre: ");
                lista[i].nombre = Console.ReadLine();

                Console.Write("Nota 1: ");
                lista[i].nota1 = Convert.ToInt32(Console.ReadLine());

                Console.Write("Nota 2: ");
                lista[i].nota2 = Convert.ToInt32(Console.ReadLine());

                Console.Write("Nota 3: ");
                lista[i].nota3 = Convert.ToInt32(Console.ReadLine());
            }

            // Llamamos a la función
            MostrarPromedios(lista);

            Console.ReadKey();
        }
    }
}