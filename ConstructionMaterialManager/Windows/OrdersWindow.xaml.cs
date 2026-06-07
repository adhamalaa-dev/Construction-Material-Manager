using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;
using System.IO;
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
using ConstructionMaterialManager.Models;
using System.ComponentModel;

namespace ConstructionMaterialManager.Windows
{
    /// <summary>
    /// Interaction logic for OrdersWindow.xaml
    /// </summary>
    public partial class OrdersWindow : Window
    {
        private AppData _appData;

        // CollectionView used for filtering and sorting orders
        private ICollectionView _ordersView;

        public OrdersWindow(AppData appData)
        {
            InitializeComponent();
            _appData = appData; // To allow Orders Window to have access to AppData

            _ordersView = CollectionViewSource.GetDefaultView(_appData.Orders);
            OrdersDataGrid.ItemsSource = _ordersView; // Bind to CollectionView

            PopulateCategoryFilter(); 
            
            CategoryFilterComboBox.SelectedIndex = 0;
            StatusFilterComboBox.SelectedIndex = 0;

            _ordersView.Refresh(); // Refresh CollectionView
        }

        // Populate Category Filter ComboBox 

        private void PopulateCategoryFilter()
        {
            CategoryFilterComboBox.Items.Clear();
            CategoryFilterComboBox.Items.Add("All");

            // Get distinct categories
            var categories = _appData.Orders
                .Select(o => o.Category)
                .Distinct()
                .ToList();

            // Add each category to the filter ComboBox
            foreach (var category in categories)
                CategoryFilterComboBox.Items.Add(category);

            CategoryFilterComboBox.SelectedIndex = 0;
        }

        // ====== Filter Events ======

        private void FilterChanged(object sender, EventArgs e)
        {
            if (_ordersView == null)
                return;

            string searchText = SearchTextBox.Text?.ToLower() ?? ""; // Get search text and convert to lowercase 

            string selectedCategory = CategoryFilterComboBox.SelectedItem as string; // Get selected category
            
            string selectedStatus = "All";  // Get selected status
            if (StatusFilterComboBox.SelectedItem is ComboBoxItem item) 
                selectedStatus = item.Content.ToString();
            
            DateTime? fromDate = FromDatePicker.SelectedDate; // Start date filter
            DateTime? toDate = ToDatePicker.SelectedDate; // End date filter

            // Filter orders based on search text, category, status, date range
            _ordersView.Filter = obj =>
            {
                Order order = obj as Order;
                if (order == null)
                    return false;

                // Search
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    if (!order.MaterialName.ToLower().Contains(searchText))
                        return false;
                }

                // Category
                if (!string.IsNullOrEmpty(selectedCategory) &&
                    selectedCategory != "All")
                {
                    if (order.Category != selectedCategory)
                        return false;
                }

                // Status
                if (selectedStatus != "All")
                {
                    if (order.Status != selectedStatus)
                        return false;
                }

                // From Date
                if (fromDate.HasValue)
                {
                    if (order.Date.Date < fromDate.Value.Date)
                        return false;
                }

                // To Date
                if (toDate.HasValue)
                {
                    if (order.Date.Date > toDate.Value.Date)
                        return false;
                }

                return true;
            };

            _ordersView.Refresh();
            UpdateFilteredStats();
        }


        //====== Orders Commands ======

        // Mark Delivered Command 

        private void MarkDelivered_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null)
                return;

            Order order = btn.DataContext as Order;
            if (order == null)
                return;

            if (order.Status == "Delivered")
            {
                MessageBox.Show("Order already delivered.");
                return;
            }

            order.Status = "Delivered";

            _ordersView.Refresh();
        }

        // Delete Order Command

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null)
                return;

            Order order = btn.DataContext as Order;
            if (order == null)
                return;

            var result = MessageBox.Show(
                "Delete this order?",
                "Confirm",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _appData.Orders.Remove(order);
            }
        }


        // ====== Summary Export ======

        // Export Summary Report 
        private void ExportSummary_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Text Files (*.txt)|*.txt";
            dialog.FileName = "SummaryReport.txt";

            if (dialog.ShowDialog() == true)
            {
                int totalMaterials = _appData.Materials.Count;
                int totalOrders = _appData.Orders.Count;
                int pendingOrders = _appData.Orders.Count(o => o.Status == "Pending");
                decimal totalRevenue = _appData.Orders.Sum(o => o.Total);

                string report =
$@"===== Construction Summary Report =====

Total Materials: {totalMaterials}
Total Orders: {totalOrders}
Pending Orders: {pendingOrders}
Total Spent: {totalRevenue} EGP

Generated On: {DateTime.Now}";

                File.WriteAllText(dialog.FileName, report);

                MessageBox.Show("Report exported successfully!",
                                "Success",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
        }


        // ====== Summary Panel ======

        // Update Filtered Stats
        private void UpdateFilteredStats()
        {
            var filteredOrders = _ordersView.Cast<Order>().ToList();

            int totalCount = filteredOrders.Count;
            int pendingCount = filteredOrders.Count(o => o.Status == "Pending");
            int deliveredCount = filteredOrders.Count(o => o.Status == "Delivered");
            decimal totalCost = filteredOrders.Sum(o => o.Total);

            FilteredCountText.Text = totalCount.ToString();
            FilteredPendingText.Text = pendingCount.ToString();
            FilteredDeliveredText.Text = deliveredCount.ToString();
            FilteredTotalText.Text = totalCost.ToString("0.##") + " EGP";
        }



    }
}
