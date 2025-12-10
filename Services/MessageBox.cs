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
                Width = 620,
                Height = 360,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                CanResize = false,
                Background = new SolidColorBrush(Color.Parse("#0A0E17"))
            };

            var border = new Border
            {
                Background = new SolidColorBrush(Color.Parse("#12171F")),
                CornerRadius = new CornerRadius(40),
                BorderBrush = new SolidColorBrush(Color.Parse("#58D68D")),
                BorderThickness = new Thickness(5),
                Padding = new Thickness(50)
            };

            var stack = new StackPanel
            {
                Spacing = 40,
                VerticalAlignment = VerticalAlignment.Center
            };

            stack.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = 32,
                FontWeight = FontWeight.SemiBold,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            });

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
                    Width = 260,
                    Height = 90,
                    Background = new SolidColorBrush(Color.Parse("#2C3E50")),
                    Foreground = new SolidColorBrush(Color.Parse("#58D68D")),
                    FontSize = 28,
                    FontWeight = FontWeight.Bold,
                    CornerRadius = new CornerRadius(45)
                };

                var yesBtn = new Button
                {
                    Content = "ДА",
                    Width = 260,
                    Height = 90,
                    Background = new SolidColorBrush(Color.Parse("#58D68D")),
                    Foreground = new SolidColorBrush(Color.Parse("#0A0E17")),
                    FontSize = 28,
                    FontWeight = FontWeight.Bold,
                    CornerRadius = new CornerRadius(45)
                };

                noBtn.Click += (_, __) =>
                {
                    result = false;
                    msgbox.Close();
                };

                yesBtn.Click += (_, __) =>
                {
                    result = true;
                    msgbox.Close();
                };

                buttonsPanel.Children.Add(noBtn);
                buttonsPanel.Children.Add(yesBtn);
            }
            else
            {
                var okBtn = new Button
                {
                    Content = "ОК",
                    Width = 320,
                    Height = 100,
                    Background = new SolidColorBrush(Color.Parse("#58D68D")),
                    Foreground = new SolidColorBrush(Color.Parse("#0A0E17")),
                    FontSize = 32,
                    FontWeight = FontWeight.Bold,
                    CornerRadius = new CornerRadius(50)
                };

                okBtn.Click += (_, __) =>
                {
                    result = true;
                    msgbox.Close();
                };

                buttonsPanel.Children.Add(okBtn);
            }

            stack.Children.Add(buttonsPanel);
            border.Child = stack;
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