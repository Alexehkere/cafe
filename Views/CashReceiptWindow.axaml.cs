using Avalonia.Controls;
using Avalonia.Interactivity;
using MyApp.Models;

namespace MyApp.Views
{
    public partial class CashReceiptWindow : Window
    {
        public CashReceiptWindow()
        {
            InitializeComponent();
        }

        public CashReceiptWindow(CashReceipt receipt, string waiterName) : this()
        {
            ReceiptIdText.Text = $"ПКО №{receipt.Id}";
            DateText.Text = $"Дата: {receipt.CreatedAt:dd.MM.yyyy HH:mm}";
            AmountText.Text = $"{receipt.Amount:C}";
            MethodText.Text = "ОПЛАТА НАЛИЧНЫМИ";
            WaiterText.Text = $"Официант: {waiterName}";
            OrderText.Text = $"Заказ №{receipt.OrderId}";
        }

        private void Close_Click(object? sender, RoutedEventArgs e) => Close();
    }
}