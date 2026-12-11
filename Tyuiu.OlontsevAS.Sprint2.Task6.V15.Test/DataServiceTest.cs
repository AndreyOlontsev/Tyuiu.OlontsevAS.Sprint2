using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.OlontsevAS.Sprint2.Task6.V15.Lib;

namespace Tyuiu.OlontsevAS.Sprint2.Task6.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDayName()
        {
            DataService ds = new DataService();
            Assert.AreEqual("понедельник", ds.FindDayName(1));
            Assert.AreEqual("понедельник", ds.FindDayName(8));
            Assert.AreEqual("воскресенье", ds.FindDayName(7));
            Assert.AreEqual("понедельник", ds.FindDayName(365));
        }
    }
}
