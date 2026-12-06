using Tyuiu.KorovinIK.Sprint6.Task2.V20.Lib;
namespace Tyuiu.KorovinIK.Sprint6.Task2.V20.Test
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
                7.83,  6.22,  6.36,  6.96, -0.52, 0.00,
                -3.30, -5.53, -6.25, -6.63, -8.24
            };

            double[] actual = ds.GetMassFunction(-5, 5);

            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
