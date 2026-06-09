namespace TP5_01
{
    internal class Program
    {
       
            static double CalcularPrecioVenta(double costoTotal, double margen)  // esto es funcion o mentodo acordarse
            {
                return costoTotal / (1 - margen);
            }

            static void Main()
            {
                Console.Write("Ingrese el costo del producto: ");
                double costo = Convert.ToDouble(Console.ReadLine());

                Console.Write("Ingrese el margen de ganancia (%): ");
                double margenPorcentaje = Convert.ToDouble(Console.ReadLine());

                double margen = margenPorcentaje / 100;

                double precioVenta = CalcularPrecioVenta(costo, margen);

                Console.WriteLine($"Precio de venta: ${precioVenta:F2}");  //interpolacion
            }
        }
    }
