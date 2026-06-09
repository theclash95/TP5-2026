namespace TP5_03
{
    internal class Program
    {
        
            static double CalcularMontoPagar(double monto, string dia)
            {
                
                if ((dia == "lunes" || dia == "martes" || dia == "miercoles")
                    && monto > 150000)
                {
                    monto = monto - (monto * 0.30);
                }

                
                else if ((dia == "jueves" || dia == "viernes")
                         && monto > 200000)
                {
                    monto = monto - (monto * 0.15);
                }

               
                else if (dia == "sabado" || dia == "domingo")
                {
                    monto = monto - (monto * 0.10);
                }

                
                return monto;
            }

            static void Main()

            {

           


            Console.Write("Ingrese monto de la compra: ");
                double monto = Convert.ToDouble(Console.ReadLine());

                Console.Write("Ingrese día: 30% ");
                string dia = Console.ReadLine().ToLower();

               
                double totalPagar = CalcularMontoPagar(monto, dia);

                Console.WriteLine($"Monto a pagar: ${totalPagar:F2}");

                Console.ReadKey();
            }
        }
    }
