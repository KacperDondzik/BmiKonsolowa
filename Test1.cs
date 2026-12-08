using KalkulatorKonsola;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static System.Net.Mime.MediaTypeNames;

namespace KalkulatorKonsola.Tests;

[TestClass]
public class KalkulatorTests
{
    [TestMethod]
    public void ObliczBmi_75kg_178cm_PowinnoWyniescOkolo23_67()
    {
        var kalkulator = new KalkulatorZdrowotny(75, 178, 25, Plec.Mezczyzna, 1.4);

        double bmi = kalkulator.ObliczBmi();

        Assert.AreEqual(23.67, bmi, 0.01);
    }
}
