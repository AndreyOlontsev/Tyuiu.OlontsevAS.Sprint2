using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.OlontsevAS.Sprint2.Task2.V6.Lib;

namespace Tyuiu.OlontsevAS.Sprint2.Task2.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea()
        {
            DataService ds = new DataService();
            Assert.IsTrue(ds.CheckDotInShadedArea(4, 4));
            Assert.IsTrue(ds.CheckDotInShadedArea(10, 10));
            Assert.IsFalse(ds.CheckDotInShadedArea(1, 1));
            Assert.IsFalse(ds.CheckDotInShadedArea(7, 4));
        }
    }
}
