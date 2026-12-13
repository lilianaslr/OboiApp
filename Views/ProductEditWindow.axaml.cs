using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Interactivity;
using OboiApp.Models;
using System;

namespace OboiApp.Views
{
    public class ProductEditWindow : Window
    {
        private DatabaseService _db;
        private ProductItem _editProduct;
        
        private TextBox _txtArticle;
        private TextBox _txtName;
        private ComboBox _cmbType;
        private TextBox _txtMinPrice;
        private TextBox _txtRollWidth;

        public ProductEditWindow(DatabaseService db, ProductItem? editProduct)
        {
            _db = db;
            _editProduct = editProduct!;
            
            this.Title = editProduct == null ? "Добавление продукта" : "Редактирование продукта";
            this.Width = 500;
            this.Height = 600; 
            this.Background = new SolidColorBrush(Color.Parse("#BBD9B2"));
            this.FontFamily = new FontFamily("Gabriola");
            this.WindowStartupLocation = WindowStartupLocation.CenterOwner;

            InitializeUI();
        }

        private void InitializeUI()
        {
            var scrollViewer = new ScrollViewer();
            var mainStack = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 15 };

            mainStack.Children.Add(new TextBlock 
            { 
                Text = _editProduct == null ? "Новый продукт" : "Редактирование", 
                FontSize = 24, 
                FontWeight = FontWeight.Bold,
                Foreground = new SolidColorBrush(Color.Parse("#2D6033")),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            mainStack.Children.Add(new TextBlock { Text = "Артикул:", FontSize = 18, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
            _txtArticle = new TextBox { FontSize = 16, PlaceholderText = "Введите артикул" };
            mainStack.Children.Add(_txtArticle);

            mainStack.Children.Add(new TextBlock { Text = "Наименование:", FontSize = 18, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
            _txtName = new TextBox { FontSize = 16, PlaceholderText = "Введите название" };
            mainStack.Children.Add(_txtName);

            mainStack.Children.Add(new TextBlock { Text = "Тип продукта:", FontSize = 18, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
            _cmbType = new ComboBox { FontSize = 16, HorizontalAlignment = HorizontalAlignment.Stretch };
            _cmbType.Items.Add("Декоративные обои");
            _cmbType.Items.Add("Фотообои");
            _cmbType.Items.Add("Обои под покраску");
            _cmbType.Items.Add("Стеклообои");
            _cmbType.SelectedIndex = 0;
            mainStack.Children.Add(_cmbType);

            mainStack.Children.Add(new TextBlock { Text = "Мин. стоимость для партнера:", FontSize = 18, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
            _txtMinPrice = new TextBox { FontSize = 16, PlaceholderText = "0.00" };
            mainStack.Children.Add(_txtMinPrice);

            mainStack.Children.Add(new TextBlock { Text = "Ширина рулона (м):", FontSize = 18, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
            _txtRollWidth = new TextBox { FontSize = 16, PlaceholderText = "0.00" };
            mainStack.Children.Add(_txtRollWidth);

            var btnPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Spacing = 20, Margin = new Avalonia.Thickness(0, 20, 0, 0) };
            
            var btnSave = new Button { Content = "Сохранить", Background = new SolidColorBrush(Color.Parse("#2D6033")), Foreground = Brushes.White, Padding = new Avalonia.Thickness(20, 8, 20, 8), FontSize = 16 };
            btnSave.Click += BtnSave_Click;
            
            var btnCancel = new Button { Content = "← Назад", Background = Brushes.Gray, Foreground = Brushes.White, Padding = new Avalonia.Thickness(20, 8, 20, 8), FontSize = 16 };
            btnCancel.Click += (s, e) => this.Close();

            btnPanel.Children.Add(btnSave);
            btnPanel.Children.Add(btnCancel);
            mainStack.Children.Add(btnPanel);

            scrollViewer.Content = mainStack;
            this.Content = scrollViewer; 

            if (_editProduct != null)
            {
                _txtArticle.Text = _editProduct.Article;
                _txtName.Text = _editProduct.Name;
                _txtMinPrice.Text = _editProduct.MinPrice.ToString();
                _txtRollWidth.Text = _editProduct.RollWidth.ToString();
                for (int i = 0; i < _cmbType.ItemCount; i++)
                {
                    if (_cmbType.Items[i].ToString() == _editProduct.TypeName)
                    {
                        _cmbType.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void BtnSave_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtArticle.Text) || string.IsNullOrWhiteSpace(_txtName.Text))
            {
                ShowError("Заполните артикул и наименование!");
                return;
            }

            if (!decimal.TryParse(_txtMinPrice.Text, out decimal price) || price < 0)
            {
                ShowError("Стоимость должна быть числом и не может быть отрицательной!");
                return;
            }

            if (!decimal.TryParse(_txtRollWidth.Text, out decimal width) || width < 0)
            {
                ShowError("Ширина должна быть числом и не может быть отрицательной!");
                return;
            }

            price = Math.Round(price, 2);
            width = Math.Round(width, 2);
            int typeId = _cmbType.SelectedIndex + 1;

            try
            {
                if (_editProduct == null)
                {
                    _db.AddProduct(_txtArticle.Text!, _txtName.Text!, typeId, price, width);
                }
                else
                {
                    _db.UpdateProduct(_editProduct.Id, _txtArticle.Text!, _txtName.Text!, typeId, price, width);
                }
                
                this.Close();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("roll_width"))
                {
                    ShowError("Ширина рулона слишком большая! Введите число поменьше (например, 1.06).");
                }
                else
                {
                    ShowError($"Ошибка базы данных: {ex.Message}");
                }
            }
        }

        private void ShowError(string message)
        {
            var errorWindow = new Window
            {
                Title = "Ошибка",
                Width = 450,
                Height = 250,
                Background = Brushes.White,
                FontFamily = new FontFamily("Gabriola"),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 15 };
            
            var titleBorder = new Border 
            { 
                Background = new SolidColorBrush(Color.Parse("#2D6033")), 
                Padding = new Avalonia.Thickness(10), 
                CornerRadius = new Avalonia.CornerRadius(5) 
            };
            var titleText = new TextBlock { Text = "Внимание", FontSize = 22, FontWeight = FontWeight.Bold, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center };
            titleBorder.Child = titleText;
            stack.Children.Add(titleBorder);

            var msgText = new TextBlock { Text = message, FontSize = 18, TextWrapping = TextWrapping.Wrap, HorizontalAlignment = HorizontalAlignment.Center, Foreground = Brushes.Black };
            stack.Children.Add(msgText);

            var btn = new Button { Content = "Понятно", HorizontalAlignment = HorizontalAlignment.Center, Background = new SolidColorBrush(Color.Parse("#2D6033")), Foreground = Brushes.White, Padding = new Avalonia.Thickness(30, 8, 30, 8), FontSize = 16, CornerRadius = new Avalonia.CornerRadius(5) };
            btn.Click += (s, e) => errorWindow.Close();
            stack.Children.Add(btn);
            
            errorWindow.Content = stack;
            errorWindow.ShowDialog(this);
        }
    }
}