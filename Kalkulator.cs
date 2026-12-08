/**
nazwa klasy: KalkulatorZdrowotny
opis klasy: Przechowuje dane pacjenta, waliduje je oraz oblicza BMI, kategorie wagowa, BMR oraz CPM.
pola: wagaKg - masa ciala w kg (double), wzrostCm - wzrost w cm (double), wiek - wiek w latach (int), plec - plec (Plec), wspolczynnikAktywnosci - wspolczynnik aktywnosci (double)
autor: Kacper Dondzik
****/
namespace KalkulatorKonsola;

public enum Plec
{
    Mezczyzna,
    Kobieta
}

public class KalkulatorZdrowotny
{
    public double WagaKg { get; }
    public double WzrostCm { get; }
    public int Wiek { get; }
    public Plec Plec { get; }
    public double WspolczynnikAktywnosci { get; }

    public KalkulatorZdrowotny(double wagaKg, double wzrostCm, int wiek, Plec plec, double wspolczynnikAktywnosci)
    {
        if (wagaKg < 1 || wagaKg > 300)
            throw new ArgumentOutOfRangeException(nameof(wagaKg), "Waga musi być w przedziale 1–300 kg.");

        if (wzrostCm < 50 || wzrostCm > 250)
            throw new ArgumentOutOfRangeException(nameof(wzrostCm), "Wzrost musi być w przedziale 50–250 cm.");

        if (wiek < 1 || wiek > 120)
            throw new ArgumentOutOfRangeException(nameof(wiek), "Wiek musi być w przedziale 1–120 lat.");

        WagaKg = wagaKg;
        WzrostCm = wzrostCm;
        Wiek = wiek;
        Plec = plec;
        WspolczynnikAktywnosci = wspolczynnikAktywnosci;
    }

    public double ObliczBmi()
    {
        double wzrostMetry = WzrostCm / 100.0;
        return WagaKg / (wzrostMetry * wzrostMetry);
    }

    public string PobierzKategorieBmi()
    {
        double bmi = ObliczBmi();
        if (bmi < 18.5) return "Niedowaga";
        if (bmi < 25.0) return "Waga prawidłowa";
        if (bmi < 30.0) return "Nadwaga";
        return "Otyłość";
    }

    public double ObliczBmr()
    {
        double baza = 10 * WagaKg + 6.25 * WzrostCm - 5 * Wiek;
        return Plec == Plec.Mezczyzna ? baza + 5 : baza - 161;
    }

    public double ObliczCpm()
    {
        return ObliczBmr() * WspolczynnikAktywnosci;
    }

    public string SformatujWynik()
    {
        double bmi = ObliczBmi();
        string kategoria = PobierzKategorieBmi();
        double cpm = ObliczCpm();
        return $"BMI: {bmi:F2} ({kategoria}) | Zapotrzebowanie (CPM): {cpm:F0} kcal";
    }
}