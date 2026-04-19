using Dll;

namespace Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void SkidkaTestNull()
        {
            double skidka = Class1.Skidka(2, 100);
            Assert.AreEqual(0, skidka);
        }

        [TestMethod]
        public void SkidkaTest()
        {
            double skidka = Class1.Skidka(5, 100);
            Assert.AreEqual(10, skidka);
        }

        [TestMethod]
        public void RashetSkidkaTest()
        {
            double rashet = Class1.Rashet(5, 100);
            Assert.AreEqual(10, rashet);
        }

        [TestMethod]
        public void ItogTest()
        {
            double itog = Class1.Itog(5, 100);
            Assert.AreEqual(90, itog);
        }

        [TestMethod]
        public void ItogTestNull()
        {
            double itog = Class1.Itog(2, 100);
            Assert.AreEqual(100, itog);
        }
    }
}
