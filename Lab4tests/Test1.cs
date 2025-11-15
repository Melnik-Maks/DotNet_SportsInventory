using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab4.SportsInventory.Enums;
using Lab4.SportsInventory.Models;
using Lab4.SportsInventory.Services;

namespace Lab4.Tests
{
    [TestClass]
    public class Tests
    {
        // 1. Загальна вага футбольного інвентарю
        [TestMethod]
        public void TestFootballWeight()
        {
            var items = new SportsEquipment[]
            {
                new FootballBall("Adidas", 0.45, SurfaceType.Grass),
                new FootballBall("Nike",   0.44, SurfaceType.Indoor),
                new TennisRacket("Babolat", 0.31, RacketMaterial.Graphite)
            };

            double total = InventoryCalculator.TotalWeightBySport(items, SportType.Football);

            Assert.AreEqual(0.89, total, 0.001);
        }

        // 2. Загальна вага тенісного інвентарю
        [TestMethod]
        public void TestTennisWeight()
        {
            var items = new SportsEquipment[]
            {
                new FootballBall("Adidas", 0.45, SurfaceType.Grass),
                new TennisRacket("Babolat", 0.31, RacketMaterial.Graphite),
                new TennisRacket("Wilson",  0.30, RacketMaterial.Aluminum)
            };

            double total = InventoryCalculator.TotalWeightBySport(items, SportType.Tennis);

            Assert.AreEqual(0.61, total, 0.001);
        }

        // 3. Перевірка тиску в межах норми
        [TestMethod]
        public void TestBallPressureOk()
        {
            var ball = new FootballBall("Adidas", 0.45, SurfaceType.Grass);

            bool ok = ball.CheckPressure(0.9);

            Assert.IsTrue(ok);
        }

        // 4. Перевірка тиску нижче норми
        [TestMethod]
        public void TestBallPressureLow()
        {
            var ball = new FootballBall("Adidas", 0.45, SurfaceType.Grass);

            bool ok = ball.CheckPressure(0.6);

            Assert.IsFalse(ok);
        }

        // 5. Перевірка тиску вище норми
        [TestMethod]
        public void TestBallPressureHigh()
        {
            var ball = new FootballBall("Adidas", 0.45, SurfaceType.Grass);

            bool ok = ball.CheckPressure(1.2);

            Assert.IsFalse(ok);
        }

        // 6. Баланс ракетки: head-light
        [TestMethod]
        public void TestRacketBalanceHeadLight()
        {
            var racket = new TennisRacket("Babolat", 0.31, RacketMaterial.Graphite);

            string balance = racket.GetBalance(295);

            Assert.AreEqual("Head-Light", balance);
        }

        // 7. Баланс ракетки: balanced
        [TestMethod]
        public void TestRacketBalanceMiddle()
        {
            var racket = new TennisRacket("Babolat", 0.31, RacketMaterial.Graphite);

            string balance = racket.GetBalance(320);

            Assert.AreEqual("Balanced", balance);
        }

        // 8. Баланс ракетки: head-heavy
        [TestMethod]
        public void TestRacketBalanceHeadHeavy()
        {
            var racket = new TennisRacket("Babolat", 0.31, RacketMaterial.Graphite);

            string balance = racket.GetBalance(345);

            Assert.AreEqual("Head-Heavy", balance);
        }

        // 9. Оцінка зносу в межах 0..1
        [TestMethod]
        public void TestWearRange()
        {
            var ball = new FootballBall("Nike", 0.44, SurfaceType.Turf);

            double wear = ball.EvaluateWear(usageHours: 500, maintenanceScore: 0.5);

            Assert.IsTrue(wear >= 0.0 && wear <= 1.0);
        }

        // 10. Термін служби зменшується при великих навантаженнях
        [TestMethod]
        public void TestServiceLifeChanges()
        {
            var racket = new TennisRacket("Wilson", 0.30, RacketMaterial.Aluminum);

            double lifeLowLoad = racket.CalculateServiceLife(yearlyHours: 50);
            double lifeHighLoad = racket.CalculateServiceLife(yearlyHours: 500);

            Assert.IsTrue(lifeLowLoad > lifeHighLoad);
            Assert.IsTrue(lifeLowLoad > 0);
            Assert.IsTrue(lifeHighLoad > 0);
        }
    }
}
