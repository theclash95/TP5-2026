namespace TP5_04
{
    internal class Program
    {
        
       
                static void Main()
                {
                    string usuario;
                    string contraseña;

                    do
                    {
                        Console.Write("Ingrese nombre de usuario: ");
                        usuario = Console.ReadLine();

                        if (!ValidarUsuario(usuario))
                        {
                            Console.WriteLine("Error: El usuario solo puede contener letras de la a a la z.");
                        }

                    } while (!ValidarUsuario(usuario));

                    do
                    {
                        Console.Write("Ingrese contraseña: ");
                        contraseña = Console.ReadLine();

                        if (!ValidarContraseña(contraseña))
                        {
                            Console.WriteLine("Error: La contraseña debe tener al menos:");
                            Console.WriteLine("- Un número");
                            Console.WriteLine("- Una mayúscula");
                            Console.WriteLine("- Una minúscula");
                            Console.WriteLine("- Un carácter especial");
                        }

                    } while (!ValidarContraseña(contraseña));

                    Console.WriteLine("\nUsuario y contraseña válidos.");
                }

                // Función para validar usuario
                static bool ValidarUsuario(string usuario)
                {
                    foreach (char c in usuario)
                    {
                        if (!char.IsLetter(c))
                        {
                            return false;
                        }
                    }
                    return true;
                }

                // Función para validar contraseña
                static bool ValidarContraseña(string contraseña)
                {
                    bool tieneNumero = false;
                    bool tieneMayuscula = false;
                    bool tieneMinuscula = false;
                    bool tieneEspecial = false;

                    foreach (char c in contraseña)
                    {
                        if (char.IsDigit(c))
                            tieneNumero = true;
                        else if (char.IsUpper(c))
                            tieneMayuscula = true;
                        else if (char.IsLower(c))
                            tieneMinuscula = true;
                        else
                            tieneEspecial = true;
                    }

                    return tieneNumero && tieneMayuscula && tieneMinuscula && tieneEspecial;
                }
            }
}