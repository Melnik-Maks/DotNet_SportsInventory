using System.Collections.Generic;
using System.Linq;
using Lab4.SportsInventory.Interfaces;

namespace Lab4.SportsInventory.Services
{
    public static class WearAnalysisService
    {
        public static double AverageWear(IEnumerable<IWearable> items, double usageHours, double maintenanceScore)
        {
            var list = items.ToList();
            if (!list.Any()) return 0.0;

            return list.Average(i => i.EvaluateWear(usageHours, maintenanceScore));
        }
    }
}
