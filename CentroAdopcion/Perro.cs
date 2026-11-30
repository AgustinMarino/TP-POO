namespace CentroAdopcion
{
    public class Perro : Animal
    {
        public Perro(string pNombre, string pRaza) : base(pNombre, pRaza)
        {
        }

        public override string HacerSonido()
        {
            return "guau guau";
        }
    }
}