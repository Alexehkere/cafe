using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Layout;
using System.Threading.Tasks;

namespace MyApp.Services
{
    public static class MessageBox
    {
        public static Task Show(Window parent, string text, string title = "Сообщение")
            => ShowInternal(parent, text, title, false);

        public static Task<bool> Show(Window parent, string text, string title, bool yesNo)
            => ShowInternal(parent, text, title, yesNo);

        private static async Task<bool> ShowInternal(Window parent, string text, string title, bool yesNo)
        {
            var msgbox = new Window
            {
                Title = title,
                Width = 1000,
                Height = 800,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                CanResize = false,
                Background = new SolidColorBrush(Color.Parse("#0A0E17"))
            };

            var border = new Border
            {
                Background = new SolidColorBrush(Color.Parse("#12171F")),
                CornerRadius = new CornerRadius(50),
                BorderBrush = new SolidColorBrush(Color.Parse("#58D68D")),
                BorderThickness = new Thickness(6),
                Padding = new Thickness(60)
            };

            var mainStack = new StackPanel
            {
                Spacing = 50,
                VerticalAlignment = VerticalAlignment.Center
            };

            // Заголовок ПКО
            mainStack.Children.Add(new TextBlock
            {
                Text = "ПРИХОДНО-КАССОВЫЙ ОРДЕР",
                FontSize = 48,
                FontWeight = FontWeight.ExtraBold,
                Foreground = new SolidColorBrush(Color.Parse("#58D68D")),
                HorizontalAlignment = HorizontalAlignment.Center
            });

            // Основные данные — в отдельном блоке
            var dataBorder = new Border
            {
                Background = new SolidColorBrush(Color.Parse("#0F141A")),
                CornerRadius = new CornerRadius(40),
                Padding = new Thickness(50)
            };

            var dataStack = new StackPanel { Spacing = 30 };

            // Здесь будет динамический текст (ты его передаёшь через MessageBox.Show)
            // Но для ПКО мы делаем красиво
            var lines = text.Split('\n');
            foreach (var line in lines)
            {
                var isAmount = line.Contains("₽") || line.Contains("Р");
                var tb = new TextBlock
                {
                    Text = line.Trim(),
                    FontSize = isAmount ? 56 : 36,
                    FontWeight = isAmount ? FontWeight.ExtraBold : FontWeight.SemiBold,
                    Foreground = isAmount ? new SolidColorBrush(Color.Parse("#58D68D")) : Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    TextAlignment = TextAlignment.Center
                };
                dataStack.Children.Add(tb);
            }

            dataBorder.Child = dataStack;
            mainStack.Children.Add(dataBorder);

            // Кнопки
            var buttonsPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Spacing = 50
            };

            bool result = false;
            var tcs = new TaskCompletionSource<bool>();

            if (yesNo)
            {
                var noBtn = new Button
                {
                    Content = "НЕТ",
                    Width = 300,
                    Height = 100,
                    Background = new SolidColorBrush(Color.Parse("#2C3E50")),
                    Foreground = new SolidColorBrush(Color.Parse("#58D68D")),
                    FontSize = 36,
                    FontWeight = FontWeight.Bold,
                    CornerRadius = new CornerRadius(50)
                };

                var yesBtn = new Button
                {
                    Content = "ДА",
                    Width = 300,
                    Height = 100,
                    Background = new SolidColorBrush(Color.Parse("#58D68D")),
                    Foreground = new SolidColorBrush(Color.Parse("#0A0E17")),
                    FontSize = 36,
                    FontWeight = FontWeight.Bold,
                    CornerRadius = new CornerRadius(50)
                };

                noBtn.Click += (_, __) => { result = false; msgbox.Close(); };
                yesBtn.Click += (_, __) => { result = true; msgbox.Close(); };

                buttonsPanel.Children.Add(noBtn);
                buttonsPanel.Children.Add(yesBtn);
            }
            else
            {
                var okBtn = new Button
                {
                    Content = "ЗАКРЫТЬ",
                    Width = 400,
                    Height = 110,
                    Background = new SolidColorBrush(Color.Parse("#58D68D")),
                    Foreground = new SolidColorBrush(Color.Parse("#0A0E17")),
                    FontSize = 40,
                    FontWeight = FontWeight.Bold,
                    CornerRadius = new CornerRadius(55)
                };

                okBtn.Click += (_, __) => { msgbox.Close(); };

                buttonsPanel.Children.Add(okBtn);
            }

            mainStack.Children.Add(buttonsPanel);
            border.Child = mainStack;
            msgbox.Content = border;

            msgbox.Closed += (_, __) =>
            {
                if (!tcs.Task.IsCompleted)
                    tcs.SetResult(result);
            };

            await msgbox.ShowDialog(parent);
            return await tcs.Task;
        }
    }
}