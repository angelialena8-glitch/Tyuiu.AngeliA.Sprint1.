using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AngeliA.Sprint1.Task0.V15.Lib;

namespace Tyuiu.AngeliA.Sprint1.Task0.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculateTest()
        {
            DataService ds = new DataService();
            int res = ds.Calculate();
            int wait = 24;
            Assert.AreEqual(wait, res);
        }
    }
}