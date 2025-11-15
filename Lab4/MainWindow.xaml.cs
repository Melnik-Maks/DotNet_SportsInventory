using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Lab4.SportsInventory.Enums;
using Lab4.SportsInventory.Models;
using Lab4.SportsInventory.Services;

namespace Lab4
{
    public partial class MainWindow : Window
    {
        private List<SportsEquipment> items = new List<SportsEquipment>();

        public MainWindow()
        {
            InitializeComponent();

            BallSurfaceBox.ItemsSource = Enum.GetValues(typeof(SurfaceType));
            RacketMaterialBox.ItemsSource = Enum.GetValues(typeof(RacketMaterial));
            var startItems = new List<SportsEquipment>
            {
                new FootballBall("Adidas", 0.45, SurfaceType.Grass),
                new FootballBall("Nike", 0.44, SurfaceType.Indoor),
                new TennisRacket("Babolat", 0.31, RacketMaterial.Graphite),
                new TennisRacket("Wilson", 0.30, RacketMaterial.Aluminum)
            };

            foreach (var item in startItems)
            {
                items.Add(item);
                string extra = "";

                if (item is FootballBall ball)
                    extra = $"покриття: {ball.Surface}";
                else if (item is TennisRacket racket)
                    extra = $"матеріал: {racket.Material}";

                ItemsList.Items.Add($"{item.Manufacturer} ({item.Type}, {item.WeightKg:0.00} кг, {extra})");
            }
            UpdateTotals();
        }

        private void AddBall_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string manufacturer = BallManufacturerBox.Text;
                double weight = double.Parse(BallWeightBox.Text);
                var surface = (SurfaceType)BallSurfaceBox.SelectedItem;

                var ball = new FootballBall(manufacturer, weight, surface);
                items.Add(ball);
                ItemsList.Items.Add($"{ball.Manufacturer} ({ball.Type}, {weight:0.00} кг, покриття: {surface})");

                UpdateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка додавання м'яча: {ex.Message}");
            }
        }

        private void AddRacket_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string manufacturer = RacketManufacturerBox.Text;
                double weight = double.Parse(RacketWeightBox.Text);
                var material = (RacketMaterial)RacketMaterialBox.SelectedItem;

                var racket = new TennisRacket(manufacturer, weight, material);
                items.Add(racket);
                ItemsList.Items.Add($"{racket.Manufacturer} ({racket.Type}, {weight:0.00} кг, іматеріал: {material})");

                UpdateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка додавання ракетки: {ex.Message}");
            }
        }

        private void UpdateTotals()
        {
            double football = InventoryCalculator.TotalWeightBySport(items, SportType.Football);
            double tennis = InventoryCalculator.TotalWeightBySport(items, SportType.Tennis);
            TotalWeightText.Text = $"Футбол: {football:0.00} кг | Теніс: {tennis:0.00} кг";
        }

        private void ComputeSelected_Click(object sender, RoutedEventArgs e)
        {
            int idx = ItemsList.SelectedIndex;
            if (idx < 0 || idx >= items.Count)
            {
                MessageBox.Show("Оберіть елемент у списку інвентарю.");
                return;
            }

            if (!double.TryParse(UsageHoursBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double usageHours))
            {
                MessageBox.Show("Невірне значення для 'Годин використання'.");
                return;
            }

            if (!double.TryParse(MaintenanceScoreBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double maintenanceScore))
            {
                MessageBox.Show("Невірне значення для 'Догляд (0..1)'.");
                return;
            }

            if (!double.TryParse(YearlyHoursBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double yearlyHours))
            {
                MessageBox.Show("Невірне значення для 'Годин на рік'.");
                return;
            }

            SportsEquipment eq = items[idx];

            try
            {
                double wear = eq.EvaluateWear(usageHours, maintenanceScore);
                double life = eq.CalculateServiceLife(yearlyHours);

                WearResultText.Text = $"Знос: {wear:0.00} (0..1)";
                LifeResultText.Text = $"Термін служби: {life:0.00} років";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка обчислення: {ex.Message}");
            }
        }
    }
}