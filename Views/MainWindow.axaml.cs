using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Interactivity;
using OboiApp.Models;
using System;
using System.IO;

namespace OboiApp.Views
{
    public partial class MainWindow : Window
    {
        private DatabaseService _db = new DatabaseService();

        public MainWindow()
        {
            InitializeComponent();
            this.FontFamily = new FontFamily("Gabriola");
            LoadData();
        }

        private void LoadData()
        {
            var products = _db.GetProducts();
            var panel = this.FindControl<StackPanel>("ProductsPanel");
            if (panel == null) return;

            panel.Children.Clear();

            var addBtn = new Button
            {
                Content = "Добавить новый продукт",
                Background = new SolidColorBrush(Color.Parse("#2D6033")),
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                Padding = new Avalonia.Thickness(20, 10, 20, 10),
                Margin = new Avalonia.Thickness(0, 0, 0, 20),
                FontSize = 18
            };
            addBtn.Click += (s, e) => OpenEditForm(null);
            panel.Children.Add(addBtn);

            foreach (var product in products)
            {
                var border = new Border
                {
                    Background = new SolidColorBrush(Color.Parse("#BBD9B2")),
                    BorderBrush = new SolidColorBrush(Color.Parse("#2D6033")),
                    BorderThickness = new Avalonia.Thickness(1),
                    CornerRadius = new Avalonia.CornerRadius(10),
                    Margin = new Avalonia.Thickness(0, 10, 0, 10),
                    Padding = new Avalonia.Thickness(15)
                };

                var cardLayout = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 15 };
                string imagePath = $"Assets/{product.Article}.jpg";
                if (!File.Exists(imagePath)) imagePath = "Assets/Наш декор.ico";

                try
                {
                    var img = new Image { Source = new Avalonia.Media.Imaging.Bitmap(imagePath), Width = 100, Height = 100, Stretch = Stretch.UniformToFill, VerticalAlignment = VerticalAlignment.Top };
                    cardLayout.Children.Add(img);
                }
                catch { }

                var textStack = new StackPanel { Spacing = 5 };
                textStack.Children.Add(new TextBlock { Text = product.Name, FontSize = 24, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
                textStack.Children.Add(new TextBlock { Text = $"Артикул: {product.Article}", FontSize = 18, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
                textStack.Children.Add(new TextBlock { Text = $"Мин. стоимость: {product.MinPrice} руб.", FontSize = 18, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });

                var editBtn = new Button { Content = "Редактировать продукт", Background = new SolidColorBrush(Color.Parse("#2D6033")), Foreground = Brushes.White, Margin = new Avalonia.Thickness(0, 10, 0, 0), HorizontalAlignment = HorizontalAlignment.Left, Padding = new Avalonia.Thickness(10, 5, 10, 5), FontSize = 14 };
                editBtn.Click += (s, e) => OpenEditForm(product);
                textStack.Children.Add(editBtn);

                var matBtn = new Button { Content = "Показать материалы", Background = new SolidColorBrush(Color.Parse("#2D6033")), Foreground = Brushes.White, Margin = new Avalonia.Thickness(0, 5, 0, 0), HorizontalAlignment = HorizontalAlignment.Left, Padding = new Avalonia.Thickness(10, 5, 10, 5), FontSize = 14 };
                matBtn.Click += (s, e) => ShowMaterialsWindow(product);
                textStack.Children.Add(matBtn);

                var calcBtn = new Button { Content = "Рассчитать закупку", Background = new SolidColorBrush(Color.Parse("#2D6033")), Foreground = Brushes.White, Margin = new Avalonia.Thickness(0, 5, 0, 0), HorizontalAlignment = HorizontalAlignment.Left, Padding = new Avalonia.Thickness(10, 5, 10, 5), FontSize = 14 };
                calcBtn.Click += (s, e) => ShowCalcWindow(product);
                textStack.Children.Add(calcBtn);

                cardLayout.Children.Add(textStack);
                border.Child = cardLayout;
                panel.Children.Add(border);
            }
        }

        private void OpenEditForm(ProductItem? product)
        {
            var formWindow = new ProductEditWindow(_db, product);
            formWindow.Closed += (s, e) => LoadData();
            formWindow.ShowDialog(this);
        }

        private void ShowMaterialsWindow(ProductItem product)
        {
            var materials = _db.GetMaterialsForProduct(product.Id);
            decimal cost = _db.CalculateProductCost(product.Id);

            var materialsWindow = new Window
            {
                Title = $"Материалы: {product.Name}",
                Width = 600, Height = 500,
                Background = new SolidColorBrush(Color.Parse("#FFFFFF")),
                FontFamily = new FontFamily("Gabriola")
            };

            var scrollViewer = new ScrollViewer();
            var mainStack = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 10 };

            var backBtn = new Button { Content = "← Назад", HorizontalAlignment = HorizontalAlignment.Left, Background = new SolidColorBrush(Color.Parse("#2D6033")), Foreground = Brushes.White, Padding = new Avalonia.Thickness(15, 5, 15, 5), FontSize = 16 };
            backBtn.Click += (sender, args) => materialsWindow.Close();
            mainStack.Children.Add(backBtn);

            mainStack.Children.Add(new TextBlock { Text = "Необходимые материалы:", FontSize = 24, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.Parse("#2D6033")), Margin = new Avalonia.Thickness(0, 10, 0, 10) });

            if (materials.Count == 0)
            {
                mainStack.Children.Add(new TextBlock { Text = "Для этого продукта не найдено материалов в базе данных.", FontSize = 18, Foreground = Brushes.Red });
            }
            else
            {
                foreach (var m in materials)
                {
                    var mBorder = new Border { Background = new SolidColorBrush(Color.Parse("#BBD9B2")), Padding = new Avalonia.Thickness(10), CornerRadius = new Avalonia.CornerRadius(5), Margin = new Avalonia.Thickness(0, 5, 0, 5) };
                    mBorder.Child = new TextBlock { Text = $"{m.Name} — {m.Quantity} {m.Unit}", FontSize = 18, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) };
                    mainStack.Children.Add(mBorder);
                }
            }

            mainStack.Children.Add(new TextBlock { Text = $"Себестоимость: {cost:F2} руб.", FontSize = 22, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.Parse("#2D6033")), Margin = new Avalonia.Thickness(0, 20, 0, 0) });

            scrollViewer.Content = mainStack;
            materialsWindow.Content = scrollViewer;
            materialsWindow.ShowDialog(this);
        }

        private void ShowCalcWindow(ProductItem product)
        {
            var calcWindow = new Window
            {
                Title = $"Расчет закупки: {product.Name}",
                Width = 550, Height = 700,
                Background = new SolidColorBrush(Color.Parse("#FFFFFF")),
                FontFamily = new FontFamily("Gabriola"),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var mainStack = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 10 };

            var backBtn = new Button { Content = "← Назад", HorizontalAlignment = HorizontalAlignment.Left, Background = new SolidColorBrush(Color.Parse("#2D6033")), Foreground = Brushes.White, Padding = new Avalonia.Thickness(15, 5, 15, 5), FontSize = 16 };
            backBtn.Click += (s, e) => calcWindow.Close();
            mainStack.Children.Add(backBtn);

            mainStack.Children.Add(new TextBlock { Text = "Введите параметры для расчета:", FontSize = 22, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.Parse("#2D6033")), Margin = new Avalonia.Thickness(0, 10, 0, 10) });

            // 1. Количество
            mainStack.Children.Add(new TextBlock { Text = "Количество продукции (шт) [целое число, например 10]:", FontSize = 15, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
            var txtQty = new TextBox { Text = "10", FontSize = 16 };
            mainStack.Children.Add(txtQty);

            // 2. Ширина
            mainStack.Children.Add(new TextBlock { Text = "Ширина рулона (м) [например 1.06]:", FontSize = 15, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
            var txtP1 = new TextBox { Text = "1.06", FontSize = 16 };
            mainStack.Children.Add(txtP1);

            // 3. Длина
            mainStack.Children.Add(new TextBlock { Text = "Длина рулона (м) [например 10]:", FontSize = 15, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
            var txtP2 = new TextBox { Text = "10", FontSize = 16 };
            mainStack.Children.Add(txtP2);

            // 4. Склад
            mainStack.Children.Add(new TextBlock { Text = "Количество на складе (ед.) [если нет - введите 0]:", FontSize = 15, Foreground = new SolidColorBrush(Color.Parse("#2D6033")) });
            var txtStock = new TextBox { Text = "0", FontSize = 16 };
            mainStack.Children.Add(txtStock);

            var resultBlock = new TextBlock { Text = "Результат появится здесь", FontSize = 18, FontWeight = FontWeight.Bold, Foreground = Brushes.DarkRed, TextWrapping = TextWrapping.Wrap, Margin = new Avalonia.Thickness(0, 20, 0, 0) };
            mainStack.Children.Add(resultBlock);

            var btnCalc = new Button { Content = "Рассчитать", Background = new SolidColorBrush(Color.Parse("#2D6033")), Foreground = Brushes.White, Padding = new Avalonia.Thickness(20, 8, 20, 8), FontSize = 16, Margin = new Avalonia.Thickness(0, 10, 0, 0) };
            
            btnCalc.Click += (s, e) =>
            {
                try
                {
                    string qtyText = txtQty.Text?.Trim() ?? "";
                    string p1Text = txtP1.Text?.Trim().Replace(',', '.') ?? ""; 
                    string p2Text = txtP2.Text?.Trim().Replace(',', '.') ?? "";
                    string stockText = txtStock.Text?.Trim().Replace(',', '.') ?? "";

                    if (string.IsNullOrEmpty(qtyText) || string.IsNullOrEmpty(p1Text) || string.IsNullOrEmpty(p2Text) || string.IsNullOrEmpty(stockText))
                    {
                        resultBlock.Text = "Ошибка: все поля должны быть заполнены!";
                        resultBlock.Foreground = Brushes.Red;
                        return;
                    }

                    if (!int.TryParse(qtyText, out int qty))
                    {
                        resultBlock.Text = "Ошибка: Количество продукции должно быть целым числом (например 10)!";
                        resultBlock.Foreground = Brushes.Red;
                        return;
                    }

                    if (!double.TryParse(p1Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double p1))
                    {
                        resultBlock.Text = "Ошибка: Ширина должна быть числом (например 1.06)!";
                        resultBlock.Foreground = Brushes.Red;
                        return;
                    }

                    if (!double.TryParse(p2Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double p2))
                    {
                        resultBlock.Text = "Ошибка: Длина должна быть числом (например 10)!";
                        resultBlock.Foreground = Brushes.Red;
                        return;
                    }

                    if (!double.TryParse(stockText, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double stock))
                    {
                        resultBlock.Text = "Ошибка: Количество на складе должно быть числом (например 0)!";
                        resultBlock.Foreground = Brushes.Red;
                        return;
                    }

                    int result = _db.CalculateMaterialPurchase(1, 1, qty, p1, p2, stock, out string errorMsg);
                    
                    if (result == -1)
                    {
                        resultBlock.Text = $"Ошибка: {errorMsg}";
                        resultBlock.Foreground = Brushes.Red;
                    }
                    else if (result == 0)
                    {
                        resultBlock.Text = "Материала на складе достаточно! Закупка не требуется.";
                        resultBlock.Foreground = Brushes.Green;
                    }
                    else
                    {
                        resultBlock.Text = $"Необходимо закупить: {result} ед. материала.";
                        resultBlock.Foreground = new SolidColorBrush(Color.Parse("#2D6033"));
                    }
                }
                catch (Exception ex)
                {
                    resultBlock.Text = $"Системная ошибка: {ex.Message}";
                    resultBlock.Foreground = Brushes.Red;
                }
            };
            
            mainStack.Children.Add(btnCalc);
            calcWindow.Content = mainStack;
            calcWindow.ShowDialog(this);
        }
    }
}