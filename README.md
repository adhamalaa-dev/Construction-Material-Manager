# Construction Material Manager 🏗️

A modern, features-rich Windows Presentation Foundation (WPF) desktop application designed for civil engineers, contractors, and project managers to estimate, track, and manage construction materials and orders.

---

## 🌟 Key Features

### 1. Interactive Dashboard
*   **Real-time Statistics:** Get instant metrics on total cataloged materials, active orders, pending orders, and total expenditures (in EGP).
*   **Data Grid Integration:** View all cataloged materials instantly with auto-filling capability for fast inspection and editing.

### 2. Multi-Category Material Cost & Quantity Calculators
The app features custom-built engineering calculators to estimate required quantities including standard safety waste buffers:
*   **Concrete Calculator:** Input dimensions (length, width, depth, quantity) to compute total volume in cubic meters ($m^3$) with a **10% safety/waste buffer**.
*   **Steel Rebar Calculator:** Input diameter, length, and count to calculate weight in kilograms and tons with a **5% waste factor** (using standard formula $\frac{d^2}{162} \times L$).
*   **Paint Calculator:** Compute required paint in liters based on surface area (or custom length $\times$ height), number of coats, and coverage efficiency.
*   **Tile Calculator:** Estimate required tile count by specifying room size, tile size (cm), and waste percentage (**5% to 20%**), rounded up to the nearest whole tile.
*   **Instant Ordering:** Convert any calculator results directly into a pending order with a single click.

### 3. Comprehensive Order Management
*   **Advanced Filtering & Search:** Search orders by material name, or filter by category (Concrete, Steel, Paint, Tiles, etc.), status, and date range.
*   **Status Tracking:** Track order lifecycle by marking items as *Pending* or *Delivered*.
*   **Export Reports:** Generate and export structured summary text reports of project expenses.

### 4. Dynamic Theme Engine
*   **Light & Dark Theme:** Seamlessly toggle between dark and light modes on the fly using custom WPF Resource Dictionaries (`DarkTheme.xaml` and `LightTheme.xaml`).

### 5. Robust Data Persistence
*   **Automatic Saving/Loading:** The application automatically saves its state to `appdata.json` upon exit and retrieves it on startup.
*   **Manual Export & Import:** Export project configuration/order books to custom JSON files, or import previous backups.
*   **Preloaded Catalog:** Generates default materials (Cement, Sand, Gravel, Rebar, Paint, Ceramics, etc.) and sample orders if no existing configuration is found.

---

## 🛠️ Architecture & Tech Stack

*   **Language & UI Framework:** C# / .NET / WPF (Windows Presentation Foundation)
*   **Design Patterns:**
    *   **Data Binding:** Utilizes WPF data-binding, `ObservableCollection<T>`, and `ICollectionView` for real-time UI synchronization, sorting, and filtering.
    *   **Notifications:** Implements `INotifyPropertyChanged` to update views upon model property modifications.
*   **Serialization:** Newtonsoft.Json (JSON processing)
*   **Project Structure:**
    *   `Models/` - Data structures (`Material.cs`, `Order.cs`, `AppData.cs`, `AppDataDto.cs`)
    *   `Windows/` - UI view definitions and logic (`MainWindow`, `CalculatorWindow`, `OrdersWindow`)
    *   `Windows/Themes/` - Resource dictionaries for Light/Dark UI styles
    *   `Helpers/` - File handling and serialization utilities (`FileHelper.cs`)

---

## 🚀 Getting Started

### Prerequisites
*   Windows OS
*   Visual Studio 2022 (with **.NET Desktop Development** workload installed)
*   .NET Framework / .NET SDK (corresponding version)

### Installation & Running
1.  Clone the repository to your local machine:
    ```bash
    git clone https://github.com/your-username/ConstructionMaterialManager.git
    ```
2.  Open the solution file `ConstructionMaterialManager.sln` in Visual Studio.
3.  Restore NuGet packages (Newtonsoft.Json will automatically download).
4.  Build and run the project (Press `F5` or click **Start**).

---

## 👤 Developer
*   **Developer:** Adham Alaaeldin
*   **Project Type:** WPF Final Project (ITI 2026)
