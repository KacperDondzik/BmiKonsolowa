using KalkulatorKonsola;

var pacjent1 = new KalkulatorZdrowotny(75, 178, 25, Plec.Mezczyzna, 1.4);
var pacjent2 = new KalkulatorZdrowotny(60, 165, 30, Plec.Kobieta, 1.2);

Console.WriteLine("Pacjent 1: " + pacjent1.SformatujWynik());
Console.WriteLine("Pacjent 2: " + pacjent2.SformatujWynik());