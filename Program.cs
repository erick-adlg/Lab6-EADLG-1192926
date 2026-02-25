using System;
class Program
{
    static void Main(string[] args)
    {
        {
            Console.WriteLine("===PROBLEMA 1===");
            bool r1 = (4 > -10) && (4 < 8);
            bool r2 = (14 % 3 == 3) || (5 == 15);
            bool r3 = true || (4! == 4);
            bool r4 = (28 % 8 + 4 * 6) >= 30;

            Console.WriteLine("El Resultado 1 es: " + r1);
            Console.WriteLine("El Resultado 2 es: " + r2);
            Console.WriteLine("El Resultado 3 es: " + r3);
            Console.WriteLine("El Resultado 4 es: " + r4);

        }
        {
            Console.WriteLine("===PROBLEMA 2===");
            Console.WriteLine("El diagrama de flujo esta en el archivo zip");
        }
        {
            Console.WriteLine("===PROBLEMA 3===");

            Console.WriteLine("Ingrese su tipo de Sangre: ");
            string tipo = Console.ReadLine().ToUpper();
            switch (tipo)
            {
                case "AB":
                    Console.WriteLine("Puede recibir sangre de todos los tipos");
                    break;
                case "AB-":
                    Console.WriteLine("Puede recibir sangre tipo: " + "O- " + "B- " + "A- " + " y " + "AB-");
                    break;
                case "A+":
                    Console.WriteLine("Puede recibir sangre tipo: " + "O- " + "O+ " + "A- " + " y " + "A+");
                    break;
                case "A-":
                    Console.WriteLine("Puede recibir sangre tipo: " + "O- " + " y " + "A-");
                    break;
                case "B+":
                    Console.WriteLine("Puede recibir sangre tipo: " + "O- " + "O+ " + "B- " + " y " + "B+");
                    break;
                case "B-":
                    Console.WriteLine("Puede recibir sangre tipo: " + "O- " + " y " + "B-");
                    break;
                case "O+":
                    Console.WriteLine("Puede recibir sangre tipo: " + "O- " + " y " + "O+");
                    break;
                case "O-":
                    Console.WriteLine("Puede recibir sangre tipo: " + "O- ");
                    break;
                default:
                    Console.WriteLine("Ingrese un tipo de sangre valido");
                    break;
            }
            {
                Console.WriteLine("===PROBLEMA 4===");

                Console.WriteLine("Ingrese el tipo de cliente (1:Regular, 2:VIP): ");
                int tipoCliente = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese la cantidad de unidades compradas");
                int unidades = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el subtotal a pagar");
                double subtotal = double.Parse(Console.ReadLine());

                double descuento = 0;

                if (unidades > 100)
                {
                    descuento = 0.15;
                }
                else if (tipoCliente == 1)
                {
                    descuento = 0.05;
                }
                else if (tipoCliente == 2)
                {
                    descuento = 0.10;
                }
                double Total = subtotal - (subtotal * descuento);

                Console.WriteLine("Descuento aplicado: " + descuento * 100 + "%");
                Console.WriteLine("Su total a pagar es de: Q." + Total);

            }
        }
    }
}

