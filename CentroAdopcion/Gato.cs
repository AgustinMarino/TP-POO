namespace CentroAdopcion
{
    public class Gato : Animal
    {
        public Gato(string pNombre, string pRaza) : base(pNombre, pRaza)
        {
        }

        public override string HacerSonido()
        {
            return "miau";
        }
    }
}