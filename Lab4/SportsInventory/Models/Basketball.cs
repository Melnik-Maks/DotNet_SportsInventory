using System;
using Lab4.SportsInventory.Enums;
using Lab4.SportsInventory.Interfaces;

namespace Lab4.SportsInventory.Models
{
    public class Basketball : SportsEquipment, IPressureCheck
    {
        public SurfaceType Surface { get; }

        public Basketball(string manufacturer, double weightKg, SurfaceType surface)
            : base(SportType.Basketball, manufacturer, weightKg)
        {
            Surface = surface;
        }

        public bool CheckPressure(double pressureBar)
        {
            return pressureBar >= 0.7 && pressureBar <= 0.9;
        }

        public override double EvaluateWear(double usageHours, double maintenanceScore)
        {
            double surfaceFactor = Surface switch
            {
                SurfaceType.Grass => 1.3,
                SurfaceType.Turf => 1.4,
                SurfaceType.Indoor => 0.9,
                _ => 1.0
            };

            maintenanceScore = Math.Clamp(maintenanceScore, 0.0, 1.0);
            double careFactor = 1.2 - 0.5 * maintenanceScore;

            double wear = (usageHours * surfaceFactor * careFactor) / 500.0;
            return Math.Clamp(wear, 0.0, 1.0);
        }

        public override double CalculateServiceLife(double yearlyHours)
        {
            if (yearlyHours <= 0) return double.PositiveInfinity;

            double baseResource = 500.0;
            double surfaceFactor = Surface switch
            {
                SurfaceType.Grass => 0.8,
                SurfaceType.Turf => 0.9,
                SurfaceType.Indoor => 1.2,
                _ => 1.0
            };

            double totalResource = baseResource * surfaceFactor;
            double years = totalResource / yearlyHours;

            return Math.Max(0.2, years);
        }
    }
}
