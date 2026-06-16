using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tamagochi.Tests
{
    [TestClass]
    public sealed class PetTest
    {
        [TestMethod]
        public void GreyCatStoreName()
        {
            var cat = new GreyCat("Cirmi");

            Assert.AreEqual("Cirmi", cat.Name);
        }

        [TestMethod]
        public void RedCatStoreName()
        {
            var cat = new RedCat("Piroska");

            Assert.AreEqual("Piroska", cat.Name);
        }

        [TestMethod]
        public void WhiteCatStoreName()
        {
            var cat = new WhiteCat("Hópihe");

            Assert.AreEqual("Hópihe", cat.Name);
        }

        [TestMethod]
        public void GreyCatHaveImagePath()
        {
            var cat = new GreyCat("Cirmi");

            Assert.IsFalse(string.IsNullOrWhiteSpace(cat.ImagePath));
        }

        [TestMethod]
        public void RedCatHaveImagePath()
        {
            var cat = new RedCat("Piroska");

            Assert.IsFalse(string.IsNullOrWhiteSpace(cat.ImagePath));
        }

        [TestMethod]
        public void WhiteCatHaveImagePath()
        {
            var cat = new WhiteCat("Hópihe");

            Assert.IsFalse(string.IsNullOrWhiteSpace(cat.ImagePath));
        }

        [TestMethod]
        public void NewPetHaveHunger()
        {
            var cat = new GreyCat("Cirmi");

            Assert.IsNotNull(cat.Hunger);
        }

        [TestMethod]
        public void NewPetHaveThirst()
        {
            var cat = new GreyCat("Cirmi");

            Assert.IsNotNull(cat.Thirst);
        }

        [TestMethod]
        public void NewPetHaveSleep()
        {
            var cat = new GreyCat("Cirmi");

            Assert.IsNotNull(cat.Sleep);
        }

        [TestMethod]
        public void NewPetHaveHappiness()
        {
            var cat = new GreyCat("Cirmi");

            Assert.IsNotNull(cat.Happiness);
        }

    }
}
