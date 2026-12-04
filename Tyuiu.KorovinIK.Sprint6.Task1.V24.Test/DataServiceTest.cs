using Tyuiu.KorovinIK.Sprint6.Task1.V24.Lib;
namespace Tyuiu.KorovinIK.Sprint6.Task1.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunction_ReturnsRoundedValuesFromMinusFiveToFive()
        {
            var dataService = new DataService();
            double[] expected =
            {
                -0.62, -16.79, -17.77, -6.30, -5.04, -6.00,
                -7.85, -2.43, 5.91, 4.33, -11.82
            };

            double[] actual = dataService.GetMassFunction(-5, 5);

            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
