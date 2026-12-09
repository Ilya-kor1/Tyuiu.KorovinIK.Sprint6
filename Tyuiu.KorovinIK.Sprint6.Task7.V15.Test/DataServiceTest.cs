using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.KorovinIK.Sprint6.Task7.V15.Lib;

namespace Tyuiu.KorovinIK.Sprint6.Task7.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        public TestContext TestContext { get; set; } = null!;

        [TestMethod]
        public void GetMatrixChangesOnlyMatchingValuesInSeventhColumn()
        {
            DataService ds = new DataService();
            string path = Path.Combine(TestContext.TestRunDirectory!, $"matrix-{Guid.NewGuid():N}.csv");
            string testData = "1,2,3,4,5,6,9\n1,2,3,4,5,6,12";
            File.WriteAllText(path, testData);
            int[,] result = ds.GetMatrix(path);

            int[,] expectedMatrix = new int[,]
            {
                { 1, 2, 3, 4, 5, 6, 3 },
                { 1, 2, 3, 4, 5, 6, 12 }
            };
            CollectionAssert.AreEqual(expectedMatrix, result);
        }
    }
}
