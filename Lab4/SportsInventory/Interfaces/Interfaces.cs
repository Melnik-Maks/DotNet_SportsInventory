using System;

namespace Lab4.SportsInventory.Interfaces
{
    /// <summary>
    /// Інтерфейс для об'єктів, у яких можна оцінити знос.
    /// </summary>
    public interface IWearable
    {
        double EvaluateWear(double usageHours, double maintenanceScore);
    }

    /// <summary>
    /// Інтерфейс для об'єктів, у яких можна порахувати термін служби.
    /// </summary>
    public interface IServiceLife
    {
        double CalculateServiceLife(double yearlyHours);
    }

    /// <summary>
    /// Інтерфейс для предметів, де важливий тиск (м'ячі, камери).
    /// </summary>
    public interface IPressureCheck
    {
        bool CheckPressure(double pressureBar);
    }

    /// <summary>
    /// Інтерфейс для предметів з балансом (ракетки тощо).
    /// </summary>
    public interface IBalanceInfo
    {
        string GetBalance(double balancePointMm);
    }
}
