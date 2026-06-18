namespace AplikacjaBankowa_Aleksandra_Mazur_16547.Baza
{
    public abstract class Karta
    {
        public string NumerKarty { get; }
        public KontoBankowe PrzypisaneKonto { get; }
        protected Karta(string numerKarty, KontoBankowe konto)
        {
            NumerKarty = numerKarty;
            PrzypisaneKonto = konto;
        }
        public abstract bool Plac(decimal kwota);
    }
}