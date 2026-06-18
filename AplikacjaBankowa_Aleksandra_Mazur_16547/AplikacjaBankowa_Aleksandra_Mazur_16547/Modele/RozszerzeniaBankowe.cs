using System;
using System.Collections.Generic;
using AplikacjaBankowa_Aleksandra_Mazur_16547.Baza;

namespace AplikacjaBankowa_Aleksandra_Mazur_16547.Modele
{
    public class KontoOszczednosciowe : KontoBankowe
    {
        public decimal Oprocentowanie { get; }
        public KontoOszczednosciowe(string numerKonta, decimal saldoPoczatkowe, decimal oprocentowanie)
            : base(numerKonta, saldoPoczatkowe)
        {
            Oprocentowanie = oprocentowanie;
        }

        public void NaliczOdsetki()
        {
            decimal odsetki = Saldo * Oprocentowanie;
            Saldo += odsetki;
            Console.WriteLine($"Naliczono odsetki: {odsetki} zł. Nowe saldo: {Saldo} zł.");
        }
    }
    public class KartaDebetowa : Karta
    {
        public KartaDebetowa(string numerKarty, KontoBankowe konto) : base(numerKarty, konto) { }

        public override bool Plac(decimal kwota)
        {
            Console.WriteLine($"Próba płatności kartą debetową na kwotę: {kwota} zł...");
            return PrzypisaneKonto.Wyplat(kwota);
        }
    }
    public class KartaKredytowa : Karta
    {
        public decimal LimitKredytowy { get; }
        private decimal WykorzystanyLimit { get; set; }

        public KartaKredytowa(string numerKarty, KontoBankowe konto, decimal limitKredytowy)
            : base(numerKarty, konto)
        {
            LimitKredytowy = limitKredytowy;
            WykorzystanyLimit = 0;
        }
        public override bool Plac(decimal kwota)
        {
            Console.WriteLine($"Próba płatności kartą kredytową na kwotę: {kwota} zł...");
            if (WykorzystanyLimit + kwota > LimitKredytowy)
            {
                Console.WriteLine("Błąd: Przekroczono limit karty kredytowej!");
                return false;
            }
            WykorzystanyLimit += kwota;
            Console.WriteLine($"Płatność udana. Wykorzystany limit: {WykorzystanyLimit}/{LimitKredytowy} zł.");
            return true;
        }
    }
    public class Klient
    {
        public string Imie { get; }
        public string Nazwisko { get; }
        public string Pesel { get; }
        public List<KontoBankowe> Konta { get; }
        public List<Karta> Karty { get; }
        public Klient(string imie, string nazwisko, string pesel)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            Pesel = pesel;
            Konta = new List<KontoBankowe>();
            Karty = new List<Karta>();
        }
        public void PokazSzczegoly()
        {
            Console.WriteLine($"Klient: {Imie} {Nazwisko} (PESEL: {Pesel})");
            Console.WriteLine("--- Konta:");
            if (Konta.Count == 0) Console.WriteLine("  Brak kont.");
            foreach (var k in Konta)
            {
                string typ = k is KontoOszczednosciowe ? "Oszczędnościowe" : "Zwykłe";
                Console.WriteLine($"  [{typ}] Numer: {k.NumerKonta} | Saldo: {k.Saldo} zł");
            }
            Console.WriteLine("--- Karty:");
            if (Karty.Count == 0) Console.WriteLine("  Brak kart.");
            foreach (var ka in Karty)
            {
                string typKarty = ka is KartaKredytowa ? "Kredytowa" : "Debetowa";
                Console.WriteLine($"  [{typKarty}] Numer: {ka.NumerKarty} (Przypisana do konta: {ka.PrzypisaneKonto.NumerKonta})");
            }
        }
    }
}