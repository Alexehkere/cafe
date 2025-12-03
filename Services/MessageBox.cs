using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia;
using System.Threading.Tasks;

namespace MyApp.Services;

public static class MessageBox
{
    public static Task Show(Window parent, string text, string title = "Сообщение")
    {
        return ShowInternal(parent, text, title, false);
    }

    public static Task<bool> Show(Window parent, string text, string title, bool yesNo)
    {
        return ShowInternal(parent, text, title, yesNo);
    }

    private static TaskCompletionSource<bool> _tcs;

    private static async Task<bool> ShowInternal(Window parent, string text, string title, bool yesNo)
    {
        var msgbox = new Window
        {
            Title = title,
            Width = 380,
            Height = 180,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false,
            Background = new SolidColorBrush(Color.Parse("#FFE4A3"))
        };

        var stack = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 15
        };

        stack.Children.Add(new TextBlock
        {
            Text = text,
            TextWrapping = TextWrapping.Wrap,
            HorizontalAlignment = HorizontalAlignment.Center,
            FontSize = 16,
            Foreground = new SolidColorBrush(Color.Parse("#6B0403")),
            FontWeight = FontWeight.Bold
        });

        var buttonsPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Center,
            Spacing = 12
        };

        bool result = false;
        _tcs = new TaskCompletionSource<bool>();

        if (yesNo)
        {
            var yesBtn = new Button
            {
                Content = "Да",
                Width = 80,
                Background = new SolidColorBrush(Color.Parse("#D23830")),
                Foreground = new SolidColorBrush(Color.Parse("#FFE4A3")),
                FontWeight = FontWeight.SemiBold,
                CornerRadius = new CornerRadius(6)
            };
            var noBtn = new Button
            {
                Content = "Нет",
                Width = 80,
                Background = new SolidColorBrush(Color.Parse("#D23830")),
                Foreground = new SolidColorBrush(Color.Parse("#FFE4A3")),
                FontWeight = FontWeight.SemiBold,
                CornerRadius = new CornerRadius(6)
            };

            yesBtn.Click += (_, __) =>
            {
                result = true;
                msgbox.Close();
                _tcs.TrySetResult(true);
            };
            noBtn.Click += (_, __) =>
            {
                msgbox.Close();
                _tcs.TrySetResult(false);
            };

            buttonsPanel.Children.Add(yesBtn);
            buttonsPanel.Children.Add(noBtn);
        }
        else
        {
            var okBtn = new Button
            {
                Content = "ОК",
                Width = 80,
                Background = new SolidColorBrush(Color.Parse("#D23830")),
                Foreground = new SolidColorBrush(Color.Parse("#FFE4A3")),
                FontWeight = FontWeight.SemiBold,
                CornerRadius = new CornerRadius(6)
            };
            okBtn.Click += (_, __) =>
            {
                msgbox.Close();
                _tcs.TrySetResult(true);
            };
            buttonsPanel.Children.Add(okBtn);
        }

        stack.Children.Add(buttonsPanel);
        msgbox.Content = stack;

        msgbox.Closed += (_, __) =>
        {
            if (!_tcs.Task.IsCompleted)
                _tcs.TrySetResult(result);
        };

        await msgbox.ShowDialog(parent);
        return await _tcs.Task;
    }
}
