using System;

namespace CentroAdopcion
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;
            CentroAdopcion centro = new CentroAdopcion();

            while (continuar)
            {
                MostrarMenu();

                Console.WriteLine("Elige una opcion");

                int respuesta = int.Parse(Console.ReadLine());

                switch (respuesta)
                {
                    case 0:
                        Console.WriteLine("chau");
                        continuar = false;
                        break;

                    case 1:
                        Console.WriteLine("Elegiste registrar una persona");
                        centro.RegistrarPersona();
                        break;

                    case 2:
                        Console.WriteLine("Elegiste mostrar la lista de personas");
                        centro.MostrarPersonas();
                        break;

                    case 3:
                        Console.WriteLine("Elegiste Mostrar Animales");
                        centro.MostrarAnimalesDisponibles();
                        break;

                    case 4:
                        Console.WriteLine("Elegiste Adoptar Animales");
                        centro.Adoptar();
                        break;

                    case 5:
                        Console.WriteLine("Elegiste Mostrar Adopciones");
                        centro.MostrarAdopciones();
                        break;

                    case 6:
                        Console.WriteLine("Elegiste Eliminar lista de adoptados");
                        centro.EliminarListaAdoptados();
                        break;
                }
            }
        }

        private static void MostrarMenu()
        {
            Console.WriteLine("1 - Registrar Persona");
            Console.WriteLine("2 - Mostrar Personas");
            Console.WriteLine("3 - Mostrar Animales");
            Console.WriteLine("4 - Adoptar Animales");
            Console.WriteLine("5 - Mostrar Adopciones");
            Console.WriteLine("6 - Eliminar lista de adoptados");
            Console.WriteLine("0 - Salir");
        }
    }
}
