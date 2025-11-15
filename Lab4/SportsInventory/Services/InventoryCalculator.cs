using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab4.SportsInventory.Enums;
using Lab4.SportsInventory.Models;

namespace Lab4.SportsInventory.Services
{
    public static class InventoryCalculator
    {
        public static double TotalWeightBySport(IEnumerable<SportsEquipment> items, SportType type)
        {
            if (items == null) return 0;
            return items.Where(i => i.Type == type).Sum(i => i.WeightKg);
        }
    }
}