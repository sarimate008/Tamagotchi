using Microsoft.VisualStudio.TestTools.UnitTesting;
using Models.Models;

namespace Tamagochi.Tests
{
    [TestClass]
    public sealed class DeathTest
    {
        [TestMethod]
        public void DeadIfAgeIs15()
        {
            var model = new GreyCat("TestCat");
            model.Age.LastUpdate = DateTime.Now.AddYears(-15);

            Assert.IsTrue(model.IsDead());
        }

        [TestMethod]
        public void DeadIfAgeIsMoreThan15()
        {
            var model = new GreyCat("TestCat");
            model.Age.LastUpdate = DateTime.Now.AddYears(-16);

            Assert.IsTrue(model.IsDead());
        }

        [TestMethod]
        public void DeadIfHungerIs0()
        {
            var model = new GreyCat("TestCat");
            model.Hunger.LastUpdate = DateTime.Now.AddMinutes(-1000);

            Assert.IsTrue(model.IsDead());
        }

        [TestMethod]
        public void DeadIfThirstIs0()
        {
            var model = new GreyCat("TestCat");
            model.Thirst.LastUpdate = DateTime.Now.AddMinutes(-1000);

            Assert.IsTrue(model.IsDead());
        }

        [TestMethod]
        public void DeadIfSleepIs0()
        {
            var model = new GreyCat("TestCat");
            model.Sleep.LastUpdate = DateTime.Now.AddMinutes(-1000);

            Assert.IsTrue(model.IsDead());
        }

        [TestMethod]
        public void DeadIfHappynessIs0()
        {
            var model = new GreyCat("TestCat");
            model.Happiness.LastUpdate = DateTime.Now.AddMinutes(-1000);

            Assert.IsTrue(model.IsDead());
        }

        [TestMethod]
        public void StatsNotNullisAlive()
        {
            var model = new GreyCat("TestCat");

            Assert.IsFalse(model.IsDead());
        }

        [TestMethod]
        public void DeadIfMoreStatsIs0()
        {
            var model = new GreyCat("TestCat");
            model.Hunger.LastUpdate = DateTime.Now.AddMinutes(-1000);
            model.Thirst.LastUpdate = DateTime.Now.AddMinutes(-1000);

            Assert.IsTrue(model.IsDead());
        }
    }
}
