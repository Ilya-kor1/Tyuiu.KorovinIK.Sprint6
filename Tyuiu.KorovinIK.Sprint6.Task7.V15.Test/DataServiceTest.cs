using Tyuiu.KorovinIK.Sprint6.Task7.V15.Lib;

namespace Tyuiu.KorovinIK.Sprint6.Task7.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void GetMatrixProcessesVariant15Csv()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "InPutDataFileTask7V15.csv");
            string[] original = File.ReadAllLines(path);
            int[,] result = new DataService().GetMatrix(path);
            int[] expectedColumn = [-19, -13, 3, -11, 12, -20, -1, -7, 3, -8];

            Assert.AreEqual(10, result.GetLength(0));
            Assert.AreEqual(10, result.GetLength(1));
            for (int row = 0; row < result.GetLength(0); row++)
            {
                string[] values = original[row].Split(';');
                for (int column = 0; column < result.GetLength(1); column++)
                {
                    int expected = column == 6 ? expectedColumn[row] : int.Parse(values[column]);
                    Assert.AreEqual(expected, result[row, column]); 
                }
            }
        }

        public TestContext TestContext { get; set; } = null!;

        [TestMethod]
        [DataRow(-12, 3, ';')]
        [DataRow(0, 3, ';')]
        [DataRow(9, 3, ';')]
        [DataRow(8, 8, ';')]
        [DataRow(10, 10, ';')]
        [DataRow(12, 12, ';')]
        [DataRow(-12, 3, ',')]
        public void GetMatrixChangesOnlyMatchingValuesInSeventhColumn(int value, int expected, char separator)
        {
            string path = Path.Combine(TestContext.TestRunDirectory!, $"matrix-{Guid.NewGuid():N}.csv");
            string input = string.Join(separator, 0, 0, 0, 0, 0, 0, value, 0);
            File.WriteAllText(path, input);

            int[,] result = new DataService().GetMatrix(path);

            Assert.AreEqual(expected, result[0, 6]);
            Assert.AreEqual(input, File.ReadAllText(path));
            Assert.AreEqual(0, result[0, 5]);
            Assert.AreEqual(0, result[0, 7]);
        }
    }
}
