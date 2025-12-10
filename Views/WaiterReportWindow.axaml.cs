using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using MyApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Views
{
    public partial class WaiterReportWindow : Window
    {
        private readonly int _waiterId;
        private readonly int _waiterShiftId;

        public WaiterReportWindow(int waiterId, int waiterShiftId)
        {
            InitializeComponent();
            _waiterId = waiterId;
            _waiterShiftId = waiterShiftId;
            this.Opened += async (_, __) => await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            using var db = new AppDbContext();

            var shift = await db.WaiterShifts
                .FirstOrDefaultAsync(s => s.Id == _waiterShiftId && s.WaiterId == _waiterId);

            if (shift == null)
            {
                TitleText.Text = "СМЕНА НЕ НАЙДЕНА";
                return;
            }

            var orders = await db.Orders
                .Where(o => o.WaiterShiftId == _waiterShiftId)
                .OrderBy(o => o.CreatedAt)
                .ToListAsync();

            TitleText.Text = "ОТЧЁТ ОФИЦИАНТА";

            ShiftInfoText.Text = $"Смена: {shift.StartAt:dd.MM.yyyy HH:mm} — {(shift.EndAt != null ? shift.EndAt.Value.ToString("HH:mm") : "Активна")}";

            ContentPanel.Children.Clear();

            // Стили для всех TextBlock
            void AddLine(string text, bool bold = false, bool green = false)
            {
                var tb = new TextBlock
                {
                    Text = text,
                    FontSize = bold ? 34 : 28,
                    FontWeight = bold ? FontWeight.ExtraBold : FontWeight.SemiBold,
                    Foreground = green ? new SolidColorBrush(Color.Parse("#58D68D")) : Brushes.White,
                    Margin = new Thickness(0, 8, 0, 8)
                };
                ContentPanel.Children.Add(tb);
            }

            void AddSeparator()
            {
                ContentPanel.Children.Add(new Separator
                {
                    Background = new SolidColorBrush(Color.Parse("#58D68D")),
                    Height = 4,
                    Margin = new Thickness(0, 20, 0, 20)
                });
            }

            // Основная инфа
            AddLine($"Всего заказов: {orders.Count}");
            var paidOrders = orders.Where(o => o.Status == "Paid").ToList();
            AddLine($"Оплачено: {paidOrders.Count}");

            var cash = paidOrders.Where(o => o.PaymentMethod == "Cash").Sum(o => o.TotalAmount);
            var card = paidOrders.Where(o => o.PaymentMethod == "Card").Sum(o => o.TotalAmount);

            AddLine($"Наличные: {cash:C}");
            AddLine($"Карта: {card:C}");

            AddSeparator();
            AddLine($"Итого выручка: {(cash + card):C}", bold: true, green: true);
            AddSeparator();

            // Список заказов — серый, читаемый
            foreach (var o in orders)
            {
                var statusText = o.Status == "Paid" ? "Оплачен" : "В работе";
                var statusColor = o.Status == "Paid" ? "#58D68D" : "#FF6B6B";

                var tb = new TextBlock
                {
                    Text = $"#{o.Id} | {o.CreatedAt:HH:mm} | Стол {o.TableNumber} | {o.TotalAmount:C} | {statusText}",
                    FontSize = 26,
                    Foreground = new SolidColorBrush(Color.Parse("#AAAAAA")),
                    Margin = new Thickness(0, 12, 0, 12)
                };
                ContentPanel.Children.Add(tb);
            }
        }

        private void Close_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => Close();
    }
}