using Tyuiu.KorovinIK.Sprint6.Task5.V7.Lib;
namespace Tyuiu.KorovinIK.Sprint6.Task5.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = @"C:\Users\Пользователь\source\repos\Tyuiu.KorovinIK.Sprint6\Tyuiu.KorovinIK.Sprint6.Task5.V7\InPutDataFileTask5V7.txt";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
