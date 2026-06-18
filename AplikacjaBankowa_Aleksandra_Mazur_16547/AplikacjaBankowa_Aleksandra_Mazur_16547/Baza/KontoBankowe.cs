using System;
namespace AplikacjaBankowa_Aleksandra_Mazur_16547.Baza
{
    public class KontoBankowe
    {
        public string NumerKonta { get; }
        public decimal Saldo { get; protected set; }
        public KontoBankowe(string numerKonta, decimal saldoPoczatkowe)
        {
            NumerKonta = numerKonta;
            Saldo = saldoPoczatkowe;
        }
        public virtual bool Wplat(decimal kwota)
        {
            if (kwota <= 0)
            {
                Console.WriteLine("Błąd: Kwota wpłaty musi być większa od zera!");
                return false;
            }
            Saldo += kwota;
            return true;
        }
        public virtual bool Wyplat(decimal kwota)
        {
            if (kwota <= 0)
            {
                Console.WriteLine("Błąd: Kwota wypłaty musi być większa od zera!");
                return false;
            }
            if (kwota > Saldo)
            {
                Console.WriteLine("Błąd: Brak wystarczających środków na koncie!");
                return false;
            }
            Saldo -= kwota;
            return true;
        }
    }
}
