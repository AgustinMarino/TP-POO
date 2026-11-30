using System;
using System.Collections.Generic;

namespace CentroAdopcion
{
    public class CentroAdopcion
    {
        private List<Animal> animalesDisponibles;
        private List<Persona> PersonasRegistradas;

        public List<Animal> GetAnimalDisponibles()
        {
            return this.animalesDisponibles;
        }

        public List<Persona> GetPersonasRegistradas()
        {
            return this.PersonasRegistradas;
        }

        public CentroAdopcion()
        {
            this.animalesDisponibles = new List<Animal>();
            this.PersonasRegistradas = new List<Persona>();

            this.animalesDisponibles.Add(new Perro("morte", "beagle"));
            this.animalesDisponibles.Add(new Perro("Eugenia", "bulldog"));
            this.animalesDisponibles.Add(new Gato("Garfield", "Siames"));

            this.PersonasRegistradas.Add(new Persona("juan ezpeleta", "11133312", 23));
            this.PersonasRegistradas.Add(new Persona("gabriela ortiz", "12345678", 25));
        }

        public void MostrarAnimalesDisponibles()
        {
            Console.WriteLine("Animales disponibles:");

            if (this.animalesDisponibles.Count == 0)
            {
                Console.WriteLine("No hay animales disponibles");
                return;
            }

            for (int i = 0; i < this.animalesDisponibles.Count; i++)
            {
                Animal a = this.animalesDisponibles[i];
                string tipo = a.GetType().Name;
                Console.WriteLine(i + tipo + "Nombre:" + a.GetNombre() + " Raza:" + a.GetRaza() + " Sonido:" + a.HacerSonido());
            }
        }

        public void RegistrarPersona()
        {
            Console.WriteLine("Ingresa nombre completo: ");
            string nombre = Console.ReadLine();

            Console.WriteLine("Ingresa DNI");
            String dni = Console.ReadLine();

            Console.WriteLine("Ingresa Edad");
            int edad = int.Parse(Console.ReadLine());

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(dni))
            {
                Console.WriteLine("ERROR, el NOMBRE o el DNI no pueden estar vacios");
                return;
            }

            if (edad < 18)
            {
                Console.WriteLine("No podes adoptar");
                return;
            }

            PersonasRegistradas.Add(new Persona(nombre, dni, edad));
        }

        public void MostrarPersonas()
        {
            if (PersonasRegistradas.Count == 0)
            {
                Console.WriteLine("no hay nadie registrado");
                return;
            }

            for (int i = 0; i < PersonasRegistradas.Count; i++)
            {
                Persona p = PersonasRegistradas[i];
                Console.WriteLine($"nombre:{p.getNombre()} dni:{p.getDni()} edad:{p.edad}");
            }
        }

        public int BuscarPersona(string dni)
        {
            if (PersonasRegistradas.Count == 0)
            {
                Console.WriteLine("no hay nadie registrado");
                return -1;
            }

            for (int i = 0; i < PersonasRegistradas.Count; i++)
            {
                Persona p = PersonasRegistradas[i];
                if (p.getDni() == dni)
                {
                    return i;
                }
            }

            return -1;
        }

        public void Adoptar()
        {
            Console.WriteLine("Ingrese su dni para comprobar si esta registrado");

            String dniResp = Console.ReadLine();

            int indice = BuscarPersona(dniResp);

            if (indice == -1)
            {
                Console.WriteLine("Persona no encontrada con ese DNI.");
                return;
            }

            if (this.animalesDisponibles.Count == 0)
            {
                Console.WriteLine("No hay animales disponibles para adoptar.");
                return;
            }

            Persona personaSeleccionada = this.PersonasRegistradas[indice];
            Console.WriteLine($"Adoptante: {personaSeleccionada.getNombre()}");

            MostrarAnimalesDisponibles();
            Console.WriteLine("Ingrese el numero del animal que desea adoptar:");

            int idxAnimal;
            if (!int.TryParse(Console.ReadLine(), out idxAnimal) || idxAnimal < 0 || idxAnimal >= this.animalesDisponibles.Count)
            {
                Console.WriteLine("el valor que ingresaste no es valido");
                return;
            }

            Animal animalElegido = this.animalesDisponibles[idxAnimal];
            personaSeleccionada.AgregarAnimalesAdoptados(animalElegido);
            this.animalesDisponibles.Remove(animalElegido);

            Console.WriteLine($"{personaSeleccionada.getNombre()} adopto a {animalElegido.GetNombre()}.");
        }

        public void MostrarAdopciones()
        {
            if (this.PersonasRegistradas.Count == 0)
            {
                Console.WriteLine("No hay personas registradas.");
                return;
            }

            for (int i = 0; i < this.PersonasRegistradas.Count; i++)
            {
                Persona p = this.PersonasRegistradas[i];
                Console.WriteLine($"\nPersona: {p.getNombre()} (DNI: {p.getDni()})");

                List<Animal> adoptados = p.GetAnimalesAdoptados();
                if (adoptados.Count == 0)
                {
                    Console.WriteLine("  -> No adopto ninguna mascota.");
                }
                else
                {
                    for (int j = 0; j < adoptados.Count; j++)
                    {
                        Animal a = adoptados[j];
                        Console.WriteLine($"  -> [{a.GetType().Name}] {a.GetNombre()} - Raza: {a.GetRaza()}");
                    }
                }
            }
        }

        public void EliminarListaAdoptados()
        {
            Console.WriteLine("Ingrese el DNI de la persona para vaciar su lista de adoptados:");
            string dni = Console.ReadLine();

            int indice = BuscarPersona(dni);
            if (indice == -1)
            {
                Console.WriteLine("Persona no encontrada.");
                return;
            }

            Persona personaSeleccionada = this.PersonasRegistradas[indice];
            List<Animal> adoptados = personaSeleccionada.GetAnimalesAdoptados();

            if (adoptados.Count == 0)
            {
                Console.WriteLine($"{personaSeleccionada.getNombre()} no tiene mascotas adoptadas.");
                return;
            }

            for (int i = adoptados.Count - 1; i >= 0; i--)
            {
                this.animalesDisponibles.Add(adoptados[i]);
            }

            personaSeleccionada.VaciarListaAdoptados();
            Console.WriteLine($"Se vacio la lista de adoptados de {personaSeleccionada.getNombre()}.");
        }
    }
}