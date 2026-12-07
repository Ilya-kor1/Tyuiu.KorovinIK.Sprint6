using Tyuiu.KorovinIK.Sprint6.Task4.V16.Lib;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
namespace Tyuiu.KorovinIK.Sprint6.Task4.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunction()
        {
            DataService ds = new DataService();
            double[] expected =
    {
        -36.41, -22.07, 5.68, 16.72, 8.35, -0.50,
          9.63,  16.29, 5.01, -22.40, -36.30
    };

            double[] actual = ds.GetMassFunction(-5, 5);

            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
