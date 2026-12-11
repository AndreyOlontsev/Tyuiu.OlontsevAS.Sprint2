using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.OlontsevAS.Sprint2.Task3.V6.Lib;

namespace Tyuiu.OlontsevAS.Sprint2.Task3.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCondition1()
        {
            DataService ds = new DataService();
            Assert.AreEqual(9, ds.Calculate(5));
        }

        [TestMethod]
        public void ValidCondition2()
        {
            DataService ds = new DataService();
            Assert.AreEqual(0.75, ds.Calculate(0));
        }

        [TestMethod]
        public void ValidCondition3()
        {
            DataService ds = new DataService();
            Assert.AreEqual(0.5, ds.Calculate(-1));
        }

        [TestMethod]
        public void ValidCondition4()
        {
            DataService ds = new DataService();
            Assert.AreEqual(-219.95, ds.Calculate(-20));
        }
    }
}
