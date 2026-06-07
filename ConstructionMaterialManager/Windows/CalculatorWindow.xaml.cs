using ConstructionMaterialManager.Models;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace ConstructionMaterialManager.Windows
{
    /// <summary>
    /// Interaction logic for CalculatorWindow.xaml
    /// </summary>
    public partial class CalculatorWindow : Window
    {
        private AppData _appData;

        public CalculatorWindow(AppData appData)
        {
            // To allow Calculator Window to have access to AppData material and orders
            InitializeComponent();
            _appData = appData; 

            OrderMaterialComboBox.ItemsSource = _appData.Materials;
        }


        //====================== Concrete Tab ======================

        private void ConcreteCalculate_Click(object sender, RoutedEventArgs e)
        {
            decimal length = decimal.Parse(ConcreteLengthTextBox.Text);
            decimal width = decimal.Parse(ConcreteWidthTextBox.Text);
            decimal depth = decimal.Parse(ConcreteDepthTextBox.Text);
            int quantity = int.Parse(ConcreteQuantityTextBox.Text);

            // Base volume
            decimal volume = length * width * depth * quantity;

            // Add 10% waste
            decimal volumeWithWaste = volume * 1.10m; // m because we are using decimal not double

            // Round to 1 decimal place (Example: 2.112 → 21.12 → 22 → 2.2)
            volumeWithWaste = Math.Ceiling(volumeWithWaste * 10) / 10;

            // Display results
            ConcreteVolumeText.Text = volume.ToString("0.###") + " m³";
            ConcreteWasteText.Text = volumeWithWaste.ToString("0.###") + " m³";

            // Save last calculated quantity for order
            _lastCalculatedQuantity = volumeWithWaste;
            OrderQuantityTextBox.Text = _lastCalculatedQuantity.ToString("0.###");
            UpdateOrderCost();
        }

        // Concrete Input Validation
        private void ValidateConcreteInput(object sender, RoutedEventArgs e)
        {
            bool isValid = true;

            // Validate Length
            if (!decimal.TryParse(ConcreteLengthTextBox.Text, out decimal length) || length <= 0)
            {
                ConcreteLengthTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                ConcreteLengthTextBox.ClearValue(Border.BorderBrushProperty);
            }

            // Validate Width
            if (!decimal.TryParse(ConcreteWidthTextBox.Text, out decimal width) || width <= 0)
            {
                ConcreteWidthTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                ConcreteWidthTextBox.ClearValue(Border.BorderBrushProperty);
            }

            // Validate Depth
            if (!decimal.TryParse(ConcreteDepthTextBox.Text, out decimal depth) || depth <= 0)
            {
                ConcreteDepthTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                ConcreteDepthTextBox.ClearValue(Border.BorderBrushProperty);
            }

            // Validate Quantity
            if (!int.TryParse(ConcreteQuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                ConcreteQuantityTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                ConcreteQuantityTextBox.ClearValue(Border.BorderBrushProperty);
            }

            // Validate Element Type
            if (ConcreteTypeComboBox.SelectedItem == null)
                isValid = false;

            ConcreteCalculateButton.IsEnabled = isValid;
        }


        // ======================= Steel Tab ======================

        private void SteelCalculate_Click(object sender, RoutedEventArgs e)
        {
            decimal diameter = decimal.Parse(
                ((ComboBoxItem)SteelDiameterComboBox.SelectedItem).Content.ToString());

            decimal length = decimal.Parse(SteelLengthTextBox.Text);
            int count = int.Parse(SteelCountTextBox.Text);

            decimal weightPerBar = (diameter * diameter) / 162m * length;

            decimal totalKg = weightPerBar * count;
            decimal totalTon = totalKg / 1000m;
            decimal wasteTon = totalTon * 1.05m;

            SteelKgText.Text = totalKg.ToString("0.###") + " kg";
            SteelTonText.Text = totalTon.ToString("0.###") + " Ton";
            SteelWasteText.Text = wasteTon.ToString("0.###") + " Ton";

            // Save last calculated quantity for order
            _lastCalculatedQuantity = wasteTon;
            OrderQuantityTextBox.Text = _lastCalculatedQuantity.ToString("0.###");
            UpdateOrderCost();
        }

        // Steel Input Validation
        private void ValidateSteelInput(object sender, RoutedEventArgs e)
        {
            if (SteelCalculateButton == null) // prevents early event crashes
                return;

            bool isValid = true;

            // Validate Diameter
            if (SteelDiameterComboBox.SelectedItem == null)
                isValid = false;

            // Validate Length
            if (!decimal.TryParse(SteelLengthTextBox.Text, out decimal length) || length <= 0)
            {
                SteelLengthTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                SteelLengthTextBox.ClearValue(Border.BorderBrushProperty);
            }

            // Validate Count
            if (!int.TryParse(SteelCountTextBox.Text, out int count) || count <= 0)
            {
                SteelCountTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                SteelCountTextBox.ClearValue(Border.BorderBrushProperty);
            }

            SteelCalculateButton.IsEnabled = isValid;
        }


        // ======================= Paint Tab ======================

        private void PaintCalculate_Click(object sender, RoutedEventArgs e)
        {
            decimal coverage = decimal.Parse(PaintCoverageTextBox.Text);
            int coats = int.Parse(((ComboBoxItem)PaintCoatsComboBox.SelectedItem).Content.ToString());

            decimal area;

            if (AreaRadio.IsChecked == true)
            {
                area = decimal.Parse(PaintAreaTextBox.Text);
            }
            else
            {
                decimal length = decimal.Parse(PaintLengthTextBox.Text);
                decimal height = decimal.Parse(PaintHeightTextBox.Text);
                area = length * height;
            }

            decimal liters = (area * coats) / coverage;

            PaintResultText.Text = liters.ToString("0.##") + " Liters";

            // Save last calculated quantity for order
            _lastCalculatedQuantity = liters;
            OrderQuantityTextBox.Text = _lastCalculatedQuantity.ToString("0.##");
            UpdateOrderCost();
        }

        // Paint Input Validation
        private void ValidatePaintInput(object sender, RoutedEventArgs e)
        {
            if (PaintCalculateButton == null)
                return;

            bool isValid = true;

            // Surface type
            if (PaintSurfaceComboBox.SelectedItem == null)
                isValid = false;

            // Coats
            if (PaintCoatsComboBox.SelectedItem == null)
                isValid = false;

            // Coverage
            if (!decimal.TryParse(PaintCoverageTextBox.Text, out decimal coverage) || coverage <= 0)
            {
                PaintCoverageTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                PaintCoverageTextBox.ClearValue(Border.BorderBrushProperty);
            }

            if (AreaRadio.IsChecked == true)
            {
                if (!decimal.TryParse(PaintAreaTextBox.Text, out decimal area) || area <= 0)
                {
                    PaintAreaTextBox.BorderBrush = Brushes.Red;
                    isValid = false;
                }
                else
                {
                    PaintAreaTextBox.ClearValue(Border.BorderBrushProperty);
                }
            }
            else
            {
                if (!decimal.TryParse(PaintLengthTextBox.Text, out decimal length) || length <= 0)
                {
                    PaintLengthTextBox.BorderBrush = Brushes.Red;
                    isValid = false;
                }
                else
                {
                    PaintLengthTextBox.ClearValue(Border.BorderBrushProperty);
                }

                if (!decimal.TryParse(PaintHeightTextBox.Text, out decimal height) || height <= 0)
                {
                    PaintHeightTextBox.BorderBrush = Brushes.Red;
                    isValid = false;
                }
                else
                {
                    PaintHeightTextBox.ClearValue(Border.BorderBrushProperty);
                }
            }

            PaintCalculateButton.IsEnabled = isValid;
        }


        // ======================= Tile Tab ======================

        private void TileCalculate_Click(object sender, RoutedEventArgs e)
        {
            decimal roomLength = decimal.Parse(TileRoomLengthTextBox.Text);
            decimal roomWidth = decimal.Parse(TileRoomWidthTextBox.Text);
            decimal wastePercent = decimal.Parse(TileWasteTextBox.Text);

            decimal tileSizeCm = decimal.Parse(
                ((ComboBoxItem)TileSizeComboBox.SelectedItem).Content.ToString());

            decimal roomArea = roomLength * roomWidth;

            decimal tileArea = (tileSizeCm / 100m) * (tileSizeCm / 100m);

            decimal tiles = roomArea / tileArea;

            tiles *= (1 + wastePercent / 100m);

            tiles = Math.Ceiling(tiles);

            TileResultText.Text = tiles + " Tiles";

            // Save last calculated quantity for order
            _lastCalculatedQuantity = tiles;
            OrderQuantityTextBox.Text = tiles.ToString();
            UpdateOrderCost();
        }


        // Tile Input Validation
        private void ValidateTileInput(object sender, RoutedEventArgs e)
        {
            if (TileCalculateButton == null)
                return;

            bool isValid = true;

            if (!decimal.TryParse(TileRoomLengthTextBox.Text, out decimal roomLength) || roomLength <= 0)
            {
                TileRoomLengthTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                TileRoomLengthTextBox.ClearValue(Border.BorderBrushProperty);
            }

            if (!decimal.TryParse(TileRoomWidthTextBox.Text, out decimal roomWidth) || roomWidth <= 0)
            {
                TileRoomWidthTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                TileRoomWidthTextBox.ClearValue(Border.BorderBrushProperty);
            }

            if (!decimal.TryParse(TileWasteTextBox.Text, out decimal waste) || waste < 5 || waste > 20)
            {
                TileWasteTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }
            else
            {
                TileWasteTextBox.ClearValue(Border.BorderBrushProperty);
            }

            if (TileSizeComboBox.SelectedItem == null)
                isValid = false;

            TileCalculateButton.IsEnabled = isValid;
        }


        // ======================= Order Tab ======================

        private decimal _lastCalculatedQuantity = 0;
        
        // Update order cost
        private void UpdateOrderCost()
        {
            if (OrderMaterialComboBox.SelectedItem is Material material &&
                decimal.TryParse(OrderQuantityTextBox.Text, out decimal quantity))
            {
                decimal total = material.UnitPrice * quantity;
                OrderTotalCostText.Text = total.ToString("0.##");
            }
            else
            {
                OrderTotalCostText.Text = "";
            }
        }

        // Add order button
        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(OrderMaterialComboBox.SelectedItem is Material material))
            {
                MessageBox.Show("Please select a material.");
                return;
            }

            if (!decimal.TryParse(OrderQuantityTextBox.Text, out decimal quantity) || quantity <= 0)
            {
                MessageBox.Show("Invalid quantity.");
                return;
            }

            decimal total = material.UnitPrice * quantity;

            int orderNumber = _appData.Orders.Count + 1;

            Order order = new Order
            {
                OrderNumber = orderNumber,
                MaterialName = material.Name,
                Category = material.Category,
                Quantity = quantity,
                Unit = material.Unit,
                UnitPrice = material.UnitPrice,
                Total = total,
                Date = DateTime.Now,
                Status = "Pending"
            };

            _appData.Orders.Add(order);

            MessageBox.Show("Order added successfully!");

            this.Close();
        }

        // Order Input Changed -> Update Order Cost
        private void OrderInputChanged(object sender, EventArgs e)
        {
            UpdateOrderCost();
        }


    }
}
