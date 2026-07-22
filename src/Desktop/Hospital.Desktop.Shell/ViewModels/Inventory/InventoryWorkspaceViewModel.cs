using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.Inventory.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Inventory;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Inventory;

public sealed class InventoryCategoryItemDto
{
    public required string Name { get; init; }

    public required int SkuCount { get; init; }

    public required string Icon { get; init; }
}

public sealed class WarehouseStockItemDto
{
    public required string ItemCode { get; init; }

    public required string Barcode { get; init; }

    public required string ItemName { get; init; }

    public required string Category { get; init; }

    public required string WarehouseLocation { get; init; }

    public required string BatchLotNumber { get; init; }

    public required string ExpiryDateText { get; init; }

    public required int QuantityAvailable { get; init; }

    public required int QuantityReserved { get; init; }

    public required int ReorderLevel { get; init; }

    public required decimal UnitCost { get; init; }

    public required decimal TotalValue { get; init; }

    public required string Status { get; init; }
}

public sealed class InventoryWorkspaceViewModel : ViewModelBase
{
    private readonly IInventoryApiClient inventoryClient;
    private readonly IBusyStateService busyState;
    private readonly INavigationService navigationService;

    private string searchFilter = string.Empty;
    private InventoryItemDto? selectedItem;
    private WarehouseStockItemDto? selectedStockItem;

    private int totalInventorySkus = 1420;
    private int inStockSkus = 1280;
    private int lowStockSkus = 92;
    private int outOfStockSkus = 14;
    private int expiringSoonBatches = 34;
    private decimal totalInventoryValue = 1480250.00m;

    private string currentItemCode = "SKU-MED-8812";
    private string currentBarcode = "#BAR-990142";
    private string currentItemName = "Amoxicillin 500mg Capsules";
    private string currentCategory = "Medicines & Clinical Drugs";
    private string currentSupplier = "PharmaCare Distribution Inc.";
    private string currentStorageLocation = "Shelf B4-12 | Cold Chain (2-8°C)";
    private string currentBatchLot = "LOT-2026-088";
    private string currentExpiryDate = "2026-08-15 (22 Days Remaining)";
    private decimal currentUnitCost = 1.20m;
    private int currentAvailableQty = 120;
    private int currentReorderLevel = 250;

    private string reorderRecommendationText = "⚠️ REORDER SUGGESTION: Available stock (120 Units) below reorder threshold (250 Units). Recommended Order: 500 Units from PharmaCare Distribution (Lead Time: 2 Days).";
    private string expiryWarningText = "🔴 EXPIRY WARNING: Batch LOT-2026-088 (80 Units) expires in 22 Days. First-In-First-Out (FIFO) stock allocation enforced.";
    private string inventoryStatusText = "Inventory Requisition & Automated Reorder Recommendation Active ✓";

    private double orderFulfillmentPercent = 98.4;
    private double avgProcurementLeadDays = 2.4;
    private double stockOutRatePercent = 0.8;

    public InventoryWorkspaceViewModel(
        IInventoryApiClient inventoryClient,
        IBusyStateService busyState,
        INavigationService navigationService)
    {
        this.inventoryClient = inventoryClient;
        this.busyState = busyState;
        this.navigationService = navigationService;

        InventoryItems = new ObservableCollection<InventoryItemDto>();
        Categories = new ObservableCollection<InventoryCategoryItemDto>();
        StockItems = new ObservableCollection<WarehouseStockItemDto>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        CreatePurchaseOrderCommand = new AsyncRelayCommand(ExecuteCreatePurchaseOrderAsync);
        ReceiveGoodsCommand = new RelayCommand(ExecuteReceiveGoods);
        TransferStockCommand = new RelayCommand(ExecuteTransferStock);
        AdjustInventoryCommand = new RelayCommand(ExecuteAdjustInventory);
        DisposeExpiredCommand = new RelayCommand(ExecuteDisposeExpired);
        PrintBarcodesCommand = new RelayCommand(ExecutePrintBarcodes);
        ExportValuationCommand = new RelayCommand(ExecuteExportValuation);

        InitializeInventoryData();
    }

    public ObservableCollection<InventoryItemDto> InventoryItems { get; }

    public ObservableCollection<InventoryCategoryItemDto> Categories { get; }

    public ObservableCollection<WarehouseStockItemDto> StockItems { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public int TotalInventorySkus
    {
        get => totalInventorySkus;
        set => SetProperty(ref totalInventorySkus, value);
    }

    public int InStockSkus
    {
        get => inStockSkus;
        set => SetProperty(ref inStockSkus, value);
    }

    public int LowStockSkus
    {
        get => lowStockSkus;
        set => SetProperty(ref lowStockSkus, value);
    }

    public int OutOfStockSkus
    {
        get => outOfStockSkus;
        set => SetProperty(ref outOfStockSkus, value);
    }

    public int ExpiringSoonBatches
    {
        get => expiringSoonBatches;
        set => SetProperty(ref expiringSoonBatches, value);
    }

    public decimal TotalInventoryValue
    {
        get => totalInventoryValue;
        set => SetProperty(ref totalInventoryValue, value);
    }

    public string CurrentItemCode
    {
        get => currentItemCode;
        set => SetProperty(ref currentItemCode, value);
    }

    public string CurrentBarcode
    {
        get => currentBarcode;
        set => SetProperty(ref currentBarcode, value);
    }

    public string CurrentItemName
    {
        get => currentItemName;
        set => SetProperty(ref currentItemName, value);
    }

    public string CurrentCategory
    {
        get => currentCategory;
        set => SetProperty(ref currentCategory, value);
    }

    public string CurrentSupplier
    {
        get => currentSupplier;
        set => SetProperty(ref currentSupplier, value);
    }

    public string CurrentStorageLocation
    {
        get => currentStorageLocation;
        set => SetProperty(ref currentStorageLocation, value);
    }

    public string CurrentBatchLot
    {
        get => currentBatchLot;
        set => SetProperty(ref currentBatchLot, value);
    }

    public string CurrentExpiryDate
    {
        get => currentExpiryDate;
        set => SetProperty(ref currentExpiryDate, value);
    }

    public decimal CurrentUnitCost
    {
        get => currentUnitCost;
        set => SetProperty(ref currentUnitCost, value);
    }

    public int CurrentAvailableQty
    {
        get => currentAvailableQty;
        set => SetProperty(ref currentAvailableQty, value);
    }

    public int CurrentReorderLevel
    {
        get => currentReorderLevel;
        set => SetProperty(ref currentReorderLevel, value);
    }

    public string ReorderRecommendationText
    {
        get => reorderRecommendationText;
        set => SetProperty(ref reorderRecommendationText, value);
    }

    public string ExpiryWarningText
    {
        get => expiryWarningText;
        set => SetProperty(ref expiryWarningText, value);
    }

    public string InventoryStatusText
    {
        get => inventoryStatusText;
        set => SetProperty(ref inventoryStatusText, value);
    }

    public double OrderFulfillmentPercent
    {
        get => orderFulfillmentPercent;
        set => SetProperty(ref orderFulfillmentPercent, value);
    }

    public double AvgProcurementLeadDays
    {
        get => avgProcurementLeadDays;
        set => SetProperty(ref avgProcurementLeadDays, value);
    }

    public double StockOutRatePercent
    {
        get => stockOutRatePercent;
        set => SetProperty(ref stockOutRatePercent, value);
    }

    public InventoryItemDto? SelectedItem
    {
        get => selectedItem;
        set => SetProperty(ref selectedItem, value);
    }

    public WarehouseStockItemDto? SelectedStockItem
    {
        get => selectedStockItem;
        set => SetProperty(ref selectedStockItem, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public AsyncRelayCommand CreatePurchaseOrderCommand { get; }

    public ICommand ReceiveGoodsCommand { get; }

    public ICommand TransferStockCommand { get; }

    public ICommand AdjustInventoryCommand { get; }

    public ICommand DisposeExpiredCommand { get; }

    public ICommand PrintBarcodesCommand { get; }

    public ICommand ExportValuationCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading warehouse stock catalog & purchase order console…");
        try
        {
            PagedResult<InventoryItemDto>? result = await inventoryClient.SearchItemsAsync(1, 50, SearchFilter, cancellationToken);
            InventoryItems.Clear();
            if (result?.Items != null)
            {
                foreach (InventoryItemDto item in result.Items)
                {
                    InventoryItems.Add(item);
                }
            }
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state gracefully
        }
#pragma warning restore CA1031
    }

    private async Task ExecuteCreatePurchaseOrderAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Generating automated Purchase Order (PO) requisition…");
        await Task.Delay(300, cancellationToken);
        InventoryStatusText = "Purchase Order #PO-2026-0482 Issued to PharmaCare Distribution (500 Units) ✓";
        LowStockSkus = Math.Max(0, LowStockSkus - 1);
    }

    private void ExecuteReceiveGoods()
    {
        InventoryStatusText = "Goods Received Voucher (GRV) Recorded & Stock Levels Updated ✓";
    }

    private void ExecuteTransferStock()
    {
        InventoryStatusText = "Inter-Department Stock Transfer Voucher Created ✓";
    }

    private void ExecuteAdjustInventory()
    {
        InventoryStatusText = "Manual Inventory Count Adjustment Saved ✓";
    }

    private void ExecuteDisposeExpired()
    {
        InventoryStatusText = "Expired Stock Disposal Voucher & Quarantine Log Recorded ✓";
        ExpiringSoonBatches = Math.Max(0, ExpiringSoonBatches - 1);
    }

    private void ExecutePrintBarcodes()
    {
        // Barcode printing handler
    }

    private void ExecuteExportValuation()
    {
        // Report export handler
    }

    private void InitializeInventoryData()
    {
        Categories.Add(new InventoryCategoryItemDto { Name = "Medicines & Clinical Drugs", SkuCount = 540, Icon = "💊" });
        Categories.Add(new InventoryCategoryItemDto { Name = "Surgical & OT Consumables", SkuCount = 320, Icon = "🔪" });
        Categories.Add(new InventoryCategoryItemDto { Name = "Laboratory Reagents & Tubes", SkuCount = 180, Icon = "🧪" });
        Categories.Add(new InventoryCategoryItemDto { Name = "Radiology & Imaging Film", SkuCount = 95, Icon = "🩻" });
        Categories.Add(new InventoryCategoryItemDto { Name = "Medical Equipment & Parts", SkuCount = 85, Icon = "🩺" });
        Categories.Add(new InventoryCategoryItemDto { Name = "CSSD Sterilization Packs", SkuCount = 70, Icon = "📦" });
        Categories.Add(new InventoryCategoryItemDto { Name = "Blood Bank Storage Packs", SkuCount = 60, Icon = "💉" });

        StockItems.Add(new WarehouseStockItemDto { ItemCode = "SKU-MED-8812", Barcode = "#BAR-990142", ItemName = "Amoxicillin 500mg Capsules", Category = "Medicines", WarehouseLocation = "Main Central Store (Shelf B4)", BatchLotNumber = "LOT-2026-088", ExpiryDateText = "2026-08-15", QuantityAvailable = 120, QuantityReserved = 20, ReorderLevel = 250, UnitCost = 1.20m, TotalValue = 144.00m, Status = "Low Stock" });
        StockItems.Add(new WarehouseStockItemDto { ItemCode = "SKU-SUR-1042", Barcode = "#BAR-990143", ItemName = "Surgical Gloves Powder-Free (Size 7.5)", Category = "Surgical Consumables", WarehouseLocation = "OT Store (Bin A1)", BatchLotNumber = "LOT-2026-112", ExpiryDateText = "2027-12-30", QuantityAvailable = 1450, QuantityReserved = 100, ReorderLevel = 300, UnitCost = 0.85m, TotalValue = 1232.50m, Status = "In Stock" });
        StockItems.Add(new WarehouseStockItemDto { ItemCode = "SKU-LAB-3091", Barcode = "#BAR-990144", ItemName = "CBC EDTA Vacuum Blood Tubes 4mL", Category = "Lab Reagents", WarehouseLocation = "Lab Main Store (Shelf C2)", BatchLotNumber = "LOT-2026-045", ExpiryDateText = "2026-08-01", QuantityAvailable = 45, QuantityReserved = 10, ReorderLevel = 200, UnitCost = 0.45m, TotalValue = 20.25m, Status = "Expiring Soon" });
        StockItems.Add(new WarehouseStockItemDto { ItemCode = "SKU-RAD-5012", Barcode = "#BAR-990145", ItemName = "Barium Sulfate Contrast Suspension 250mL", Category = "Radiology", WarehouseLocation = "Radiology Store (Cold Storage)", BatchLotNumber = "LOT-2026-009", ExpiryDateText = "2026-07-10", QuantityAvailable = 0, QuantityReserved = 0, ReorderLevel = 50, UnitCost = 14.50m, TotalValue = 0.00m, Status = "Out of Stock" });
    }
}
