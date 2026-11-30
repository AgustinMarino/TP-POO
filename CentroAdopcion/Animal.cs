using System;

namespace CentroAdopcion
{
    public abstract class Animal
    {
        private string Nombre;
        private string Raza;

        public string GetNombre()
        {
            return this.Nombre;
        }

        public string GetRaza()
        {
            return this.Raza;
        }

        public Animal(string pNombre, string pRaza)
        {
            this.Nombre = pNombre;
            this.Raza = pRaza;
        }

        public abstract string HacerSonido();
    }
}