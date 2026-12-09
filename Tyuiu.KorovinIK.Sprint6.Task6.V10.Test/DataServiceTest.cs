using Tyuiu.KorovinIK.Sprint6.Task6.V10.Lib;
namespace Tyuiu.KorovinIK.Sprint6.Task6.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CollectTextFromFile()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, """
                    nXkwQYzgZ tsCms LlckTwkpaAGTvLPc
                    fthzqqL XcNHugFmbsRgVVfsgHNGuUC
                    SeRTRfFeAxzn raCml PzLyVamXVcmNn
                    dlezsxTS z KxFxadaTMeBz BRW pSuA
                    tVMMaxdnYJoY EUAji hntD RTmxxVdu
                    """);

                DataService ds = new DataService();

                string actual = ds.CollectTextFromFile(path);
                string wait = "nXkwQYzgZ LlckTwkpaAGTvLPc";
                Assert.AreEqual(wait, actual);
            }
            finally
            {
                File.Delete(path);
            }

        }
    }
}
