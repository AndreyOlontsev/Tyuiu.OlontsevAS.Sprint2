using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.OlontsevAS.Sprint2.Task4.V10.Lib;

namespace Tyuiu.OlontsevAS.Sprint2.Task4.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCondition1()
        {
            DataService ds = new DataService();
            Assert.AreEqual(4, ds.Calculate(1, 1));
        }

        [TestMethod]
        public void ValidCondition2()
        {
            DataService ds = new DataService();
            Assert.AreEqual(50, ds.Calculate(5, 1));
        }
    }
}
