using ConstructionMaterialManager.Helpers;
using ConstructionMaterialManager.Models;
using ConstructionMaterialManager.Windows;
using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace ConstructionMaterialManager.Windows
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private AppData _appData = new AppData();

        public MainWindow()
        {
            InitializeComponent();

            // for loading data on app start
            FileHelper.Load(_appData);
            UpdateSummaryCards();

            MaterialsCountStatusText.Text = $"Materials: {_appData.Materials.Count}";
            LastSavedText.Text = "Last Saved: --";

            // ----------------- MainWindow -----------------

            MaterialsDataGrid.ItemsSource = _appData.Materials;

            // CollectionChanged Event Subscription (for updating summary cards)
            _appData.Materials.CollectionChanged += Materials_CollectionChanged;
            _appData.Orders.CollectionChanged += Orders_CollectionChanged;

            foreach (var order in _appData.Orders)
            {
                order.PropertyChanged += Order_PropertyChanged;
            }

            UpdateSummaryCards();

            // Load default material catalog if empty
            if (!_appData.Materials.Any())
            {
                var defaults = GetDefaultCatalog();

                foreach (var material in defaults)
                    _appData.Materials.Add(material);
            }

            // Load default orders if empty
            if (!_appData.Orders.Any())
            {
                var defaults = GetDefaultOrders();

                foreach (var order in defaults)
                    _appData.Orders.Add(order);
            }
        }

        // +++++++++++++++++++++++++++++++++++++++ MainWindow +++++++++++++++++++++++++++++++++++++++

        //========== Add Material ==========

        // Add Material Button Click
        private void AddMaterialButton_Click(object sender, RoutedEventArgs e)
        {
            decimal price = decimal.Parse(PriceTextBox.Text);
            Material material = new Material
            {
                Name = NameTextBox.Text,
                Category = ((ComboBoxItem)CategoryComboBox.SelectedItem).Content.ToString(),
                Unit = ((ComboBoxItem)UnitComboBox.SelectedItem).Content.ToString(),
                UnitPrice = price
            };

            _appData.Materials.Add(material);

            // Refresh DataGrid would be used if we didn't use ObservableCollection<T>
            // MaterialsDataGrid.Items.Refresh();

            ClearInputs();
        }
        // Clear Inputs Method
        private void ClearInputs()
        {
            NameTextBox.Clear();
            CategoryComboBox.SelectedIndex = -1;
            UnitComboBox.SelectedIndex = -1;
            PriceTextBox.Clear();
        }


        //========== Summary Cards ==========

        // Summary Cards Update Event Handler
        private void Materials_CollectionChanged(object sender,
            System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            UpdateSummaryCards();
            MaterialsCountStatusText.Text = $"Materials: {_appData.Materials.Count}";
        }

        // Summary Cards Update Method
        private void UpdateSummaryCards()
        {
            // Materials count
            CatalogCountText.Text = _appData.Materials.Count.ToString();

            // Update StatusBar materials count
            MaterialsCountStatusText.Text = $"Materials: {_appData.Materials.Count}";

            // Orders count
            OrdersCountText.Text = _appData.Orders.Count.ToString();

            // Pending count
            int pendingCount = _appData.Orders.Count(o => o.Status == "Pending");  
            PendingText.Text = $"Pending: {pendingCount}";

            // Total revenue
            decimal totalRevenue = _appData.Orders.Sum(o => o.Total);
            TotalSpentText.Text = $"EGP {totalRevenue:0.##}";
        }


        private void Orders_CollectionChanged(object sender,
            System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (Order order in e.NewItems)
                {
                    order.PropertyChanged += Order_PropertyChanged;
                }
            }

            UpdateSummaryCards();
        }

        private void Order_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Status")
            {
                UpdateSummaryCards();
            }
        }


        //========== Delete Material ==========

        // Delete Material Button Click and Validation
        private void DeleteMaterial_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;

            if (btn == null)
                return;

            Material material = btn.DataContext as Material; // The button is inside a DataTemplate
                                                             // so the DataContext automatically becomes the row’s object (Material).

            if (material == null)
                return;

            // Confirm Delete Message
            var result = MessageBox.Show(
                $"Delete {material.Name}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _appData.Materials.Remove(material);
            }
        }

        //========== Material Input Validation ==========

        private void ValidateMaterialInput(object sender, RoutedEventArgs e)
        {
            bool isValid = true;

            // Validate Name
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                NameTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else if (_appData.Materials.Any(m =>
            m.Name.Equals(NameTextBox.Text, StringComparison.OrdinalIgnoreCase))) // No material names duplication allowed
            {
                NameTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                NameTextBox.ClearValue(Border.BorderBrushProperty);
            }

            // Validate Category
            if (CategoryComboBox.SelectedItem == null)
                isValid = false;

            // Validate Unit
            if (UnitComboBox.SelectedItem == null)
                isValid = false;

            // Validate Price
            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price <= 0)
            {
                PriceTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                PriceTextBox.ClearValue(Border.BorderBrushProperty);
            }

            AddMaterialButton.IsEnabled = isValid;
        }

        //========== Calculator Window Opening ==========
        private void OpenCalculator_Click(object sender, RoutedEventArgs e)
        {
            CalculatorWindow window = new CalculatorWindow(_appData);
            window.ShowDialog();
            // Now both windows share the SAME AppData object
        }

        // ========== Closing Event Handler ==========
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var result = MessageBox.Show(
                "Do you want to save changes before closing?",
                "Save Confirmation",
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                FileHelper.Save(_appData);
            }
            else if (result == MessageBoxResult.Cancel)
            {
                e.Cancel = true;
            }
        }


        //========== File Menu ==========

        private void File_Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "JSON Files (*.json)|*.json";
            dialog.DefaultExt = ".json";
            dialog.FileName = "construction_data.json";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    AppDataDto dto = new AppDataDto
                    {
                        Materials = _appData.Materials.ToList(),
                        Orders = _appData.Orders.ToList()
                    };

                    string json = Newtonsoft.Json.JsonConvert
                        .SerializeObject(dto, Newtonsoft.Json.Formatting.Indented);

                    System.IO.File.WriteAllText(dialog.FileName, json);

                    LastSavedText.Text = $"Last Saved: {DateTime.Now:dd/MM/yyyy HH:mm}";

                    MessageBox.Show("Data saved successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving: " + ex.Message);
                }
            }
        }

        //========== File Menu ==========

        // Load File Button Click

        private void File_Load_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON Files (*.json)|*.json";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string json = System.IO.File.ReadAllText(dialog.FileName);

                    AppDataDto dto =
                        Newtonsoft.Json.JsonConvert.DeserializeObject<AppDataDto>(json);

                    if (dto == null)
                    {
                        MessageBox.Show("Invalid data file.");
                        return;
                    }

                    _appData.Materials.Clear();
                    _appData.Orders.Clear();

                    if (dto.Materials != null)
                    {
                        foreach (var material in dto.Materials)
                            _appData.Materials.Add(material);
                    }

                    if (dto.Orders != null)
                    {
                        foreach (var order in dto.Orders)
                            _appData.Orders.Add(order);
                    }

                    UpdateSummaryCards();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Invalid file format.\n" + ex.Message);
                }

                LastSavedText.Text = $"Loaded: {DateTime.Now:dd/MM/yyyy HH:mm}";
                MaterialsCountStatusText.Text = $"Materials: {_appData.Materials.Count}";
            }
        }

        // File Exit Button Click

        private void File_Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }


        // ========== Help Menu ==========

        // Help About Button Click
        private void Help_About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Construction Material Manager\n\n" +
                "Developed by: Adham Alaaeldin\n" +
                "WPF Final Project\n" +
                "2026",
                "About",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        //========== Open Orders ==========

        private void OpenOrders_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow window = new OrdersWindow(_appData);
            window.ShowDialog();
        }


        // =========== Default Catalog ==========

        // Material Default Catalog
        private List<Material> GetDefaultCatalog()
        {
            return new List<Material>
            {
                new Material { Name="Cement", Category="Concrete", Unit="Ton", UnitPrice=2500 },
                new Material { Name="Sand", Category="Concrete", Unit="m³", UnitPrice=350 },
                new Material { Name="Gravel", Category="Concrete", Unit="m³", UnitPrice=450 },

                new Material { Name="Rebar 12mm", Category="Steel", Unit="Ton", UnitPrice=38000 },
                new Material { Name="Rebar 16mm", Category="Steel", Unit="Ton", UnitPrice=37500 },

                new Material { Name="Emulsion Paint", Category="Paint", Unit="Liter", UnitPrice=180 },
                new Material { Name="Oil Paint", Category="Paint", Unit="Liter", UnitPrice=280 },

                new Material { Name="Ceramic 60x60", Category="Tiles", Unit="m²", UnitPrice=320 },
                new Material { Name="Porcelain 80x80", Category="Tiles", Unit="m²", UnitPrice=550 },

                new Material { Name="Nails 5cm", Category="General", Unit="kg", UnitPrice=85 }
            };
        }

        // Order Default Catalog
        private List<Order> GetDefaultOrders()
        {
            return new List<Order>
            {
                new Order
                { OrderNumber = 1, MaterialName = "Cement", Category = "Concrete",  Quantity = 5, Unit = "Ton", UnitPrice = 2500, Date = DateTime.Today.AddDays(-5), Status = "Pending", Total = 12500 },
                new Order
                { OrderNumber = 2, MaterialName = "Sand", Category = "Concrete", Quantity = 2, Unit = "m³", UnitPrice = 350, Date = DateTime.Today.AddDays(-3), Status = "Pending", Total = 1050 },
                new Order
                { OrderNumber = 3, MaterialName = "Rebar 12mm", Category = "Steel", Quantity = 3, Unit = "Ton", UnitPrice = 38000, Date = DateTime.Today.AddDays(-1), Status = "Pending", Total = 76000 },
                new Order
                { OrderNumber = 4, MaterialName = "Ceramic 60x60", Category = "Tiles", Quantity = 4, Unit = "m²", UnitPrice = 320, Date = DateTime.Today.AddDays(-10), Status = "Delivered", Total = 1280 },
                new Order
                { OrderNumber = 5, MaterialName = "Nails 5cm", Category = "General", Quantity = 2, Unit = "kg", UnitPrice = 85, Date = DateTime.Today.AddDays(-8), Status = "Delivered", Total = 170 },

            };
        }


        //========== MaterialsDataGrid Selected Row Fill ============

        private void MaterialsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MaterialsDataGrid.SelectedItem is Material material)
            {
                NameTextBox.Text = material.Name;
                PriceTextBox.Text = material.UnitPrice.ToString();
            }
        }


        // ========== Toggle Theme ==========

        bool isDark = false;

        private void ToggleTheme_Click(object sender, RoutedEventArgs e)
        {
            var dict = new ResourceDictionary();

            if (isDark)
                dict.Source = new Uri("Windows/Themes/LightTheme.xaml", UriKind.Relative);
            else
                dict.Source = new Uri("Windows/Themes/DarkTheme.xaml", UriKind.Relative);

            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(dict);

            isDark = !isDark;
        }


    }
}
