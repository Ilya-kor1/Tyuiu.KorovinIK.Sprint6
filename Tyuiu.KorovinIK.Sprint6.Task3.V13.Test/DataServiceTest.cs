using Tyuiu.KorovinIK.Sprint6.Task3.V13.Lib;
namespace Tyuiu.KorovinIK.Sprint6.Task3.V13.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Calculate()
        {
            int[,] matrix =
    {
        { -7,   34, -2, 25,   5 },
        { -16, -12, 30, -3,  17 },
        {  3,  -15, 12,  5,  -5 },
        { 17,   22, -3, 32, -11 },
        {  9,   28,  1, -9,  -2 }
    };

            int[,] expected =
            {
        { -7,  -15, -2, 25,   5 },
        { -16, -12, 30, -3,  17 },
        {  3,   22, 12,  5,  -5 },
        { 17,   28, -3, 32, -11 },
        {  9,   34,  1, -9,  -2 }
    };

            DataService ds = new DataService();
            int[,] actual = ds.Calculate(matrix);

            Assert.AreEqual(expected.GetLength(0), actual.GetLength(0));
            Assert.AreEqual(expected.GetLength(1), actual.GetLength(1));

            
        }
    }
}
