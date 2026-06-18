using System;
using System.Collections.Generic;
using AplikacjaBankowa_Aleksandra_Mazur_16547.Baza;
using AplikacjaBankowa_Aleksandra_Mazur_16547.Modele;
class Program
{
    static List<Klient> klienci = new List<Klient>();
    static void Main(string[] args)
    {
        InicjalizujDaneTestowe();
        bool uruchomiony = true;
        while (uruchomiony)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=== SYSTEM BANKOWY ===");
            Console.ResetColor();
            Console.WriteLine("1. Dodaj klienta");
            Console.WriteLine("2. Pokaż listę klientów");
            Console.WriteLine("3. Dodaj konto klientowi");
            Console.WriteLine("4. Dodaj kartę klientowi");
            Console.WriteLine("5. Wpłać pieniądze na konto");
            Console.WriteLine("6. Wypłać pieniądze z konta");
            Console.WriteLine("7. Wyślij przelew między kontami");
            Console.WriteLine("8. Płatność kartą");
            Console.WriteLine("9. Pokaż szczegóły klienta");
            Console.WriteLine("0. Zakończ program");
            Console.Write("Wybierz opcję: ");

            string wybor = Console.ReadLine();
            Console.WriteLine();

            switch (wybor)
            {
                case "1": DodajKlienta(); break;
                case "2": PokazKlientow(); break;
                case "3": DodajKonto(); break;
                case "4": DodajKarte(); break;
                case "5": WplacPieniadze(); break;
                case "6": WyplacPieniadze(); break;
                case "7": WykonajPrzelew(); break;
                case "8": ZaplacKarta(); break;
                case "9": PokazSzczegolyKlienta(); break;
                case "0": uruchomiony = false; break;
                default: Console.WriteLine("Niepoprawny wybór, spróbuj ponownie."); break;
            }
        }
    }
    static void InicjalizujDaneTestowe()
    {
        Klient k1 = new Klient("Jan", "Kowalski", "12345678901");
        KontoBankowe konto1 = new KontoBankowe("PL01", 1000);
        k1.Konta.Add(konto1);
        k1.Karty.Add(new KartaDebetowa("CARD-01", konto1));
        klienci.Add(k1);

        Klient k2 = new Klient("Anna", "Nowak", "98765432109");
        KontoOszczednosciowe konto2 = new KontoOszczednosciowe("PL02", 5000, 0.05m);
        k2.Konta.Add(konto2);
        klienci.Add(k2);
    }
    static void DodajKlienta()
    {
        Console.Write("Podaj imię: ");
        string imie = Console.ReadLine();
        Console.Write("Podaj nazwisko: ");
        string nazwisko = Console.ReadLine();
        Console.Write("Podaj PESEL: ");
        string pesel = Console.ReadLine();

        klienci.Add(new Klient(imie, nazwisko, pesel));
        Console.WriteLine("Klient został pomyślnie dodany!");
    }
    static void PokazKlientow()
    {
        Console.WriteLine("--- Lista klientów banku ---");
        for (int i = 0; i < klienci.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {klienci[i].Imie} {klienci[i].Nazwisko} (PESEL: {klienci[i].Pesel})");
        }
    }
    static void DodajKonto()
    {
        PokazKlientow();
        Console.Write("Wybierz numer klienta: ");
        if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= klienci.Count)
        {
            var klient = klienci[idx - 1];
            Console.WriteLine("1. Zwykłe konto\n2. Konto oszczędnościowe");
            string typ = Console.ReadLine();

            string nrKonta = "PL" + new Random().Next(1000, 9999);
            Console.Write("Podaj wpłatę początkową: ");
            decimal.TryParse(Console.ReadLine(), out decimal wplata);

            if (typ == "2")
            {
                klient.Konta.Add(new KontoOszczednosciowe(nrKonta, wplata, 0.06m));
                Console.WriteLine($"Dodano konto oszczędnościowe o numerze: {nrKonta}");
            }
            else
            {
                klient.Konta.Add(new KontoBankowe(nrKonta, wplata));
                Console.WriteLine($"Dodano konto zwykłe o numerze: {nrKonta}");
            }
        }
    }
    static void DodajKarte()
    {
        PokazKlientow();
        Console.Write("Wybierz numer klienta: ");
        if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= klienci.Count)
        {
            var klient = klienci[idx - 1];
            if (klient.Konta.Count == 0)
            {
                Console.WriteLine("Klient nie posiada żadnego konta! Najpierw stwórz konto.");
                return;
            }

            Console.WriteLine("Wybierz konto, do którego przypisać kartę:");
            for (int i = 0; i < klient.Konta.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {klient.Konta[i].NumerKonta}");
            }
            int.TryParse(Console.ReadLine(), out int kIdx);
            var wybraneKonto = klient.Konta[kIdx - 1];

            Console.WriteLine("1. Karta Debetowa\n2. Karta Kredytowa");
            string typ = Console.ReadLine();
            string nrKarty = "CARD-" + new Random().Next(1000, 9999);

            if (typ == "2")
            {
                klient.Karty.Add(new KartaKredytowa(nrKarty, wybraneKonto, 2000m));
                Console.WriteLine($"Dodano kartę kredytową: {nrKarty} z limitem 2000 zł");
            }
            else
            {
                klient.Karty.Add(new KartaDebetowa(nrKarty, wybraneKonto));
                Console.WriteLine($"Dodano kartę debetową: {nrKarty}");
            }
        }
    }
    static void WplacPieniadze()
    {
        var konto = ZnajdzKontoPoNumerze();
        if (konto != null)
        {
            Console.Write("Podaj kwotę do wpłaty: ");
            decimal.TryParse(Console.ReadLine(), out decimal kwota);
            if (konto.Wplat(kwota)) Console.WriteLine("Wpłata zrealizowana pomyślnie.");
        }
    }
    static void WyplacPieniadze()
    {
        var konto = ZnajdzKontoPoNumerze();
        if (konto != null)
        {
            Console.Write("Podaj kwotę do wypłaty: ");
            decimal.TryParse(Console.ReadLine(), out decimal kwota);
            if (konto.Wyplat(kwota)) Console.WriteLine("Wypłata zrealizowana pomyślnie.");
        }
    }
    static void WykonajPrzelew()
    {
        Console.WriteLine("--- KONTO ŹRÓDŁOWE ---");
        var zKonta = ZnajdzKontoPoNumerze();
        if (zKonta == null) return;

        Console.WriteLine("--- KONTO DOCELOWE ---");
        var doKonta = ZnajdzKontoPoNumerze();
        if (doKonta == null) return;

        Console.Write("Podaj kwotę przelewu: ");
        decimal.TryParse(Console.ReadLine(), out decimal kwota);

        if (zKonta.Wyplat(kwota))
        {
            doKonta.Wplat(kwota);
            Console.WriteLine("Przelew został wysłany i odebrany pomyślnie!");
        }
    }
    static void ZaplacKarta()
    {
        PokazKlientow();
        Console.Write("Wybierz klienta: ");
        int.TryParse(Console.ReadLine(), out int idx);
        var klient = klienci[idx - 1];

        if (klient.Karty.Count == 0)
        {
            Console.WriteLine("Ten klient nie ma żadnej karty.");
            return;
        }

        Console.WriteLine("Wybierz kartę:");
        for (int i = 0; i < klient.Karty.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {klient.Karty[i].NumerKarty}");
        }
        int.TryParse(Console.ReadLine(), out int cIdx);

        Console.Write("Podaj kwotę płatności: ");
        decimal.TryParse(Console.ReadLine(), out decimal kwota);

        klient.Karty[cIdx - 1].Plac(kwota);
    }
    static void PokazSzczegolyKlienta()
    {
        PokazKlientow();
        Console.Write("Wybierz numer klienta, by zobaczyć szczegóły: ");
        if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= klienci.Count)
        {
            Console.WriteLine("\n====================================");
            klienci[idx - 1].PokazSzczegoly();
            Console.WriteLine("====================================");
        }
    }
    static KontoBankowe ZnajdzKontoPoNumerze()
    {
        Console.Write("Podaj numer konta (np. PL01, PL02): ");
        string nr = Console.ReadLine();
        foreach (var k in klienci)
        {
            foreach (var konto in k.Konta)
            {
                if (konto.NumerKonta.Equals(nr, StringComparison.OrdinalIgnoreCase)) return konto;
            }
        }
        Console.WriteLine("Nie znaleziono konta o takim numerze!");
        return null;
    }
}