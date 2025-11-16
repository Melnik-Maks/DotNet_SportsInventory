using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab4.SportsInventory.Enums;
using Lab4.SportsInventory.Interfaces;

namespace Lab4.SportsInventory.Models
{
    public abstract class SportsEquipment: IWearable, IServiceLife
    {
        public SportType Type { get; }
        public string Manufacturer { get; }
        public double WeightKg { get; }

        protected SportsEquipment(SportType type, string manufacturer, double weightKg)
        {
            if (string.IsNullOrWhiteSpace(manufacturer))
                throw new ArgumentException("Manufacturer is required.", nameof(manufacturer));
            if (weightKg <= 0)
                throw new ArgumentOutOfRangeException(nameof(weightKg), "Weight must be positive.");

            Type = type;
            Manufacturer = manufacturer;
            WeightKg = weightKg;
        }
    
        public abstract double EvaluateWear(double usageHours, double maintenanceScore);

        public abstract double CalculateServiceLife(double yearlyHours);

        public override string ToString() => $"{Type} - {Manufacturer} ({WeightKg:0.00} кг)";
    }
}