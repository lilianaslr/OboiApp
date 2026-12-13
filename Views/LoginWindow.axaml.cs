using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Interactivity;
using OboiApp.Models;
using System;

namespace OboiApp.Views
{
    public class LoginWindow : Window
    {
        private DatabaseService _db = new DatabaseService();
        private TextBox _txtLogin;
        private TextBox _txtPassword;

        public LoginWindow()
        {
            this.Title = "Вход в систему - Наш декор";
            this.Width = 400;
            this.Height = 480; 
            this.Background = new SolidColorBrush(Color.Parse("#FFFFFF"));
            this.FontFamily = new FontFamily("Gabriola");
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            InitializeUI();
        }

        private void InitializeUI()
        {
            var mainStack = new StackPanel { Margin = new Avalonia.Thickness(30), Spacing = 15, VerticalAlignment = VerticalAlignment.Center };

            var headerStack = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Spacing = 10, Margin = new Avalonia.Thickness(0, 0, 0, 20) };
            headerStack.Children.Add(new Image { Source = new Avalonia.Media.Imaging.Bitmap("Assets/Наш декор.ico"), Width = 40, Height = 40 });
            headerStack.Children.Add(new TextBlock { Text = "Вход", FontSize = 32, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.Parse("#2D6033")), VerticalAlignment = VerticalAlignment.Center });
            mainStack.Children.Add(headerStack);

            mainStack.Children.Add(new TextBlock { Text = "Логин:", FontSize = 18, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
            _txtLogin = new TextBox { FontSize = 16, PlaceholderText = "Введите логин (admin)" };
            mainStack.Children.Add(_txtLogin);

            mainStack.Children.Add(new TextBlock { Text = "Пароль:", FontSize = 18, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
            _txtPassword = new TextBox { FontSize = 16, PasswordChar = '●', PlaceholderText = "Введите пароль (123)" };
            mainStack.Children.Add(_txtPassword);

            // ЯВНО ЗАДАЕМ ЗЕЛЕНЫЙ ЦВЕТ И БЕЛЫЙ ТЕКСТ
            var btnLogin = new Button 
            { 
                Content = "Войти в систему", 
                Background = new SolidColorBrush(Color.Parse("#2D6033")), // Зеленый фон
                Foreground = Brushes.White, // Белый текст
                HorizontalAlignment = HorizontalAlignment.Stretch, 
                Padding = new Avalonia.Thickness(10, 15, 10, 15), 
                FontSize = 18, 
                Margin = new Avalonia.Thickness(0, 20, 0, 0),
                CornerRadius = new Avalonia.CornerRadius(5)
            };
            btnLogin.Click += BtnLogin_Click;
            mainStack.Children.Add(btnLogin);

            this.Content = mainStack;
        }

        private void BtnLogin_Click(object? sender, RoutedEventArgs e)
        {
            string? login = _txtLogin.Text?.Trim();
            string? password = _txtPassword.Text?.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите логин и пароль!");
                return;
            }

            if (_db.Login(login, password))
            {
                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                ShowError("Неверный логин или пароль!");
            }
        }

        private void ShowError(string message)
        {
            var errorWindow = new Window
            {
                Title = "Ошибка входа",
                Width = 350,
                Height = 200,
                Background = Brushes.White,
                FontFamily = new FontFamily("Gabriola"),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            var stack = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 15 };
            
            stack.Children.Add(new TextBlock { Text = "Внимание", FontSize = 22, FontWeight = FontWeight.Bold, Foreground = Brushes.DarkRed, HorizontalAlignment = HorizontalAlignment.Center });
            stack.Children.Add(new TextBlock { Text = message, FontSize = 18, TextWrapping = TextWrapping.Wrap, HorizontalAlignment = HorizontalAlignment.Center, Foreground = Brushes.Black });
            
            var btn = new Button { Content = "Понятно", HorizontalAlignment = HorizontalAlignment.Center, Background = new SolidColorBrush(Color.Parse("#2D6033")), Foreground = Brushes.White, Padding = new Avalonia.Thickness(30, 5, 30, 5) };
            btn.Click += (s, e) => errorWindow.Close();
            stack.Children.Add(btn);
            
            errorWindow.Content = stack;
            errorWindow.ShowDialog(this);
        }
    }
}