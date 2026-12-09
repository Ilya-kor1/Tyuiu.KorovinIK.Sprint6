
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KorovinIK.Sprint6.Task6.V10.Lib
{
    public class DataService : ISprint6Task6V10
    {
        public string CollectTextFromFile(string path)
        {
            string res = "";

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words=line.Split(' ');

                    foreach (string word in words)
                    {
                        if(word.Contains('w'))
                        {
                            res = res + word + " ";
                        }
                    }
                }
            }
            return res.TrimEnd();
        }
    }
}
