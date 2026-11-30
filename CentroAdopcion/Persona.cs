using System.Collections.Generic;

namespace CentroAdopcion
{
    public class Persona
    {
        private string Nombre;
        private string dni;
        public int edad;
        private List<Animal> animalesAdoptados;

        public string getNombre()
        {
            return this.Nombre;
        }

        public string getDni()
        {
            return this.dni;
        }

        public List<Animal> GetAnimalesAdoptados()
        {
            return this.animalesAdoptados;
        }

        public Persona(string pNombre, string pDni, int pEdad)
        {
            Nombre = pNombre;
            edad = pEdad;
            this.dni = pDni;
            this.animalesAdoptados = new List<Animal>();
        }

        public void AgregarAnimalesAdoptados(Animal pAnimal)
        {
            if (pAnimal != null)
            {
                this.animalesAdoptados.Add(pAnimal);
            }
        }

        public void VaciarListaAdoptados()
        {
            this.animalesAdoptados.Clear();
        }
    }
}