using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab4.SportsInventory.Enums;
using Lab4.SportsInventory.Interfaces;
using Lab4.SportsInventory.Models;
using Lab4.SportsInventory.Services;

namespace Lab4.Tests
{
    [TestClass]
    public class Tests
    {
        [TestMethod]
        public void FootballWeight_Total()
        {
            var items = new SportsEquipment[]
            {
                new FootballBall("Adidas", 0.45, SurfaceType.Grass),
                new FootballBall("Nike",   0.44, SurfaceType.Indoor),
                new TennisRacket("Babolat",0.31, RacketMaterial.Graphite)
            };

            double total = InventoryCalculator.TotalWeightBySport(items, SportType.Football);

            Assert.AreEqual(0.89, total, 0.001);
        }

        [TestMethod]
        public void TennisWeight_Total()
        {
            var items = new SportsEquipment[]
            {
                new FootballBall("Adidas", 0.45, SurfaceType.Grass),
                new TennisRacket("Babolat",0.31, RacketMaterial.Graphite),
                new TennisRacket("Wilson", 0.30, RacketMaterial.Aluminum)
            };

            double total = InventoryCalculator.TotalWeightBySport(items, SportType.Tennis);

            Assert.AreEqual(0.61, total, 0.001);
        }

        [TestMethod]
        public void BallPressure_Ok()
        {
            var ball = new FootballBall("Adidas", 0.45, SurfaceType.Grass);

            bool ok = ball.CheckPressure(0.9);

            Assert.IsTrue(ok);
        }

        [TestMethod]
        public void BallPressure_Low()
        {
            var ball = new FootballBall("Adidas", 0.45, SurfaceType.Grass);

            bool ok = ball.CheckPressure(0.6);

            Assert.IsFalse(ok);
        }

        [TestMethod]
        public void BallPressure_High()
        {
            var ball = new FootballBall("Adidas", 0.45, SurfaceType.Grass);

            bool ok = ball.CheckPressure(1.2);

            Assert.IsFalse(ok);
        }

        [TestMethod]
        public void RacketBalance_HeadLight()
        {
            var racket = new TennisRacket("Babolat", 0.31, RacketMaterial.Graphite);

            string balance = racket.GetBalance(295);

            Assert.AreEqual("Head-Light", balance);
        }

        [TestMethod]
        public void RacketBalance_Balanced()
        {
            var racket = new TennisRacket("Babolat", 0.31, RacketMaterial.Graphite);

            string balance = racket.GetBalance(320);

            Assert.AreEqual("Balanced", balance);
        }

        [TestMethod]
        public void RacketBalance_HeadHeavy()
        {
            var racket = new TennisRacket("Babolat", 0.31, RacketMaterial.Graphite);

            string balance = racket.GetBalance(345);

            Assert.AreEqual("Head-Heavy", balance);
        }

        [TestMethod]
        public void Wear_InRange()
        {
            var ball = new FootballBall("Nike", 0.44, SurfaceType.Turf);

            double wear = ball.EvaluateWear(500, 0.5);

            Assert.IsTrue(wear >= 0.0 && wear <= 1.0);
        }

        [TestMethod]
        public void ServiceLife_Changes()
        {
            var racket = new TennisRacket("Wilson", 0.30, RacketMaterial.Aluminum);

            double lifeLow = racket.CalculateServiceLife(50);
            double lifeHigh = racket.CalculateServiceLife(500);

            Assert.IsTrue(lifeLow > lifeHigh);
            Assert.IsTrue(lifeLow > 0);
            Assert.IsTrue(lifeHigh > 0);
        }


        [TestMethod]
        public void BasketballPressure_Ok()
        {
            var ball = new Basketball("Spalding", 0.62, SurfaceType.Indoor);

            bool ok = ball.CheckPressure(0.8);

            Assert.IsTrue(ok);
        }

        [TestMethod]
        public void BasketballPressure_TooHigh()
        {
            var ball = new Basketball("Spalding", 0.62, SurfaceType.Indoor);

            bool ok = ball.CheckPressure(1.1);

            Assert.IsFalse(ok);
        }

        [TestMethod]
        public void WearableList_Polymorphism()
        {
            IWearable fBall = new FootballBall("Adidas", 0.45, SurfaceType.Grass);
            IWearable racket = new TennisRacket("Babolat", 0.31, RacketMaterial.Graphite);
            IWearable bBall = new Basketball("Spalding", 0.62, SurfaceType.Indoor);

            var list = new List<IWearable> { fBall, racket, bBall };

            double avgWear = WearAnalysisService.AverageWear(list, 500, 0.5);

            Assert.IsTrue(avgWear >= 0.0 && avgWear <= 1.0);
        }

        [TestMethod]
        public void PressureCheck_Polymorphism()
        {
            var list = new List<IPressureCheck>
            {
                new FootballBall("Adidas", 0.45, SurfaceType.Grass),
                new Basketball("Spalding", 0.62, SurfaceType.Indoor)
            };

            bool firstOk = list[0].CheckPressure(0.9);
            bool secondOk = list[1].CheckPressure(0.8);

            Assert.IsTrue(firstOk);
            Assert.IsTrue(secondOk);
        }
    }
}
