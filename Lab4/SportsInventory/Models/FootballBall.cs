using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab4.SportsInventory.Enums;
using Lab4.SportsInventory.Interfaces;

namespace Lab4.SportsInventory.Models
{
    public class FootballBall : SportsEquipment, IPressureCheck
    {
        public SurfaceType Surface { get; }

        public FootballBall(string manufacturer, double weightKg, SurfaceType surface)
            : base(SportType.Football, manufacturer, weightKg)
        {
            Surface = surface;
        }

        public bool CheckPressure(double currentBar)
        {
            return currentBar >= 0.8 && currentBar <= 1.0;
        }

        public override double EvaluateWear(double usageHours, double maintenanceScore)
        {
            double surfaceFactor = Surface switch
            {
                SurfaceType.Grass => 1.0,
                SurfaceType.Turf => 1.25,
                SurfaceType.Indoor => 0.85,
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
                SurfaceType.Grass => 1.0,
                SurfaceType.Turf => 0.8,
                SurfaceType.Indoor => 1.2,
                _ => 1.0
            };

            double totalResource = baseResource * surfaceFactor;
            return Math.Max(0.2, totalResource / yearlyHours);
        }
    }
}