using Models.HelpClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tamagochi.Tests
{
    [TestClass]
    public class NeedTest
    {

        [TestMethod]
        public void StatsDecreaseAfterOneMinute()
        {
            var need = new Need();
            need.LastUpdate = DateTime.Now.AddMinutes(-1);

            Assert.AreEqual(9, need.GetValue());
        }

        [TestMethod]
        public void StatsDecreaseAfterFiveMinutes()
        {
            var need = new Need();
            need.LastUpdate = DateTime.Now.AddMinutes(-5);

            Assert.AreEqual(5, need.GetValue());
        }

        [TestMethod]
        public void StatsNotGoBelowZero()
        {
            var need = new Need();
            need.LastUpdate = DateTime.Now.AddMinutes(-1000);

            Assert.AreEqual(0, need.GetValue());
        }

        [TestMethod]
        public void StatWithMultiplierShouldDecreaseFaster()
        {
            var need = new Need();
            need.multiplier = 2;
            need.LastUpdate = DateTime.Now.AddMinutes(-2);

            Assert.AreEqual(6, need.GetValue());
        }

        [TestMethod]
        public void StatsRemainAfterCatCreated()
        {
            var need = new Need();

            Assert.AreEqual(10, need.GetValue());
        }
    }
}
