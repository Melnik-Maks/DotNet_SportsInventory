using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab4.SportsInventory.Enums;
using Lab4.SportsInventory.Interfaces;

namespace Lab4.SportsInventory.Models
{
    public class TennisRacket : SportsEquipment, IBalanceInfo   
    {
        public RacketMaterial Material { get; }

        public TennisRacket(string manufacturer, double weightKg, RacketMaterial material)
            : base(SportType.Tennis, manufacturer, weightKg)
        {
            Material = material;
        }

        public string GetBalance(double balancePointMm)
        {
            if (balancePointMm < 300) return "Head-Light";
            if (balancePointMm > 340) return "Head-Heavy";
            return "Balanced";
        }

        public override double EvaluateWear(double usageHours, double maintenanceScore)
        {
            double materialFactor = Material switch
            {
                RacketMaterial.Wood => 1.3,
                RacketMaterial.Aluminum => 1.0,
                RacketMaterial.Graphite => 0.85,
                _ => 1.0
            };

            maintenanceScore = Math.Clamp(maintenanceScore, 0.0, 1.0);
            double careFactor = 1.2 - 0.5 * maintenanceScore;

            double wear = (usageHours * materialFactor * careFactor) / 800.0;
            return Math.Clamp(wear, 0.0, 1.0);
        }

        public override double CalculateServiceLife(double yearlyHours)
        {
            if (yearlyHours <= 0) return double.PositiveInfinity;

            double baseResource = Material switch
            {
                RacketMaterial.Wood => 600.0,
                RacketMaterial.Aluminum => 800.0,
                RacketMaterial.Graphite => 950.0,
                _ => 800.0
            };

            return Math.Max(0.3, baseResource / yearlyHours);
        }
    }
}
