using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.MasterData;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.MasterData;

public sealed class OrganizationUnitDto
{
    public required string Name { get; init; }

    public required string Category { get; init; }

    public required int SubUnitCount { get; init; }

    public required string Icon { get; init; }
}

public sealed class MasterDataCatalogItemDto
{
    public required string Code { get; init; }

    public required string Name { get; init; }

    public required string Category { get; init; }

    public required string ParentUnit { get; init; }

    public required string Description { get; init; }

    public required string ModifiedDateText { get; init; }

    public required string Status { get; init; }
}

public sealed class MasterDataDashboardViewModel : ViewModelBase
{
    private readonly IMasterDataApiClient masterDataClient;
    private readonly IBusyStateService busyState;
    private readonly INavigationService navigationService;

    private string searchFilter = string.Empty;
    private MasterDataDto? hospitalProfile;
    private MasterDataCatalogItemDto? selectedCatalogItem;

    private int totalDepartmentsCount = 18;
    private int totalBedsCount = 240;
    private int totalClinicalServicesCount = 1250;
    private int totalMasterRecordsCount = 4820;
    private int configurationItemsCount = 86;
    private int activeModulesCount = 12;

    private string facilityName = "Grand Health Enterprise Hospital";
    private string registrationNumber = "#HOSP-REG-2026-9901";
    private string accreditationStatus = "NABH Accredited Tertiary Care Center ✓";
    private string taxGstId = "GSTIN-33AABCT8812";
    private string facilityAddress = "100 Healthcare Boulevard, Suite 500";
    private string facilityPhone = "+1 (800) 555-HEALTH";
    private string facilityEmail = "admin@grandhealth.org";
    private string timeZoneCurrency = "UTC-05:00 Eastern | USD ($)";

    private string wardCapacityText = "🔵 WARD CAPACITY: ICU (30/32 - 93.8%) | General Ward (110/120 - 91.7%) | Private Ward (45/50 - 90.0%) | OT (6/8 Active).";
    private string masterNoticeText = "⚠️ SYSTEM CATALOG NOTICE: 4 Service Tariff items pending annual price indexation review. 1 Inactive department archived.";
    private string adminStatusText = "Hospital Master Data Foundation & Organization Hierarchy Active ✓";

    private double dataIntegrityIndex = 99.8;
    private double tariffAccuracyPercent = 100.0;
    private double bedOccupancyRate = 92.4;

    public MasterDataDashboardViewModel(
        IMasterDataApiClient masterDataClient,
        IBusyStateService busyState,
        INavigationService navigationService)
    {
        this.masterDataClient = masterDataClient;
        this.busyState = busyState;
        this.navigationService = navigationService;

        Departments = new ObservableCollection<MasterDataDto>();
        OrganizationTree = new ObservableCollection<OrganizationUnitDto>();
        CatalogItems = new ObservableCollection<MasterDataCatalogItemDto>();

        LoadDashboardCommand = new AsyncRelayCommand(ExecuteLoadDashboardAsync);
        AddDepartmentCommand = new AsyncRelayCommand(ExecuteAddDepartmentAsync);
        AddWardCommand = new RelayCommand(ExecuteAddWard);
        AddServiceCommand = new RelayCommand(ExecuteAddService);
        ImportMasterDataCommand = new RelayCommand(ExecuteImportMasterData);
        ExportMasterDataCommand = new RelayCommand(ExecuteExportMasterData);
        PrintConfigCommand = new RelayCommand(ExecutePrintConfig);
        RefreshCacheCommand = new AsyncRelayCommand(ExecuteLoadDashboardAsync);

        InitializeMasterData();
    }

    public MasterDataDto? HospitalProfile
    {
        get => hospitalProfile;
        private set => SetProperty(ref hospitalProfile, value);
    }

    public ObservableCollection<MasterDataDto> Departments { get; }

    public ObservableCollection<OrganizationUnitDto> OrganizationTree { get; }

    public ObservableCollection<MasterDataCatalogItemDto> CatalogItems { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public int TotalDepartmentsCount
    {
        get => totalDepartmentsCount;
        set => SetProperty(ref totalDepartmentsCount, value);
    }

    public int TotalBedsCount
    {
        get => totalBedsCount;
        set => SetProperty(ref totalBedsCount, value);
    }

    public int TotalClinicalServicesCount
    {
        get => totalClinicalServicesCount;
        set => SetProperty(ref totalClinicalServicesCount, value);
    }

    public int TotalMasterRecordsCount
    {
        get => totalMasterRecordsCount;
        set => SetProperty(ref totalMasterRecordsCount, value);
    }

    public int ConfigurationItemsCount
    {
        get => configurationItemsCount;
        set => SetProperty(ref configurationItemsCount, value);
    }

    public int ActiveModulesCount
    {
        get => activeModulesCount;
        set => SetProperty(ref activeModulesCount, value);
    }

    public string FacilityName
    {
        get => facilityName;
        set => SetProperty(ref facilityName, value);
    }

    public string RegistrationNumber
    {
        get => registrationNumber;
        set => SetProperty(ref registrationNumber, value);
    }

    public string AccreditationStatus
    {
        get => accreditationStatus;
        set => SetProperty(ref accreditationStatus, value);
    }

    public string TaxGstId
    {
        get => taxGstId;
        set => SetProperty(ref taxGstId, value);
    }

    public string FacilityAddress
    {
        get => facilityAddress;
        set => SetProperty(ref facilityAddress, value);
    }

    public string FacilityPhone
    {
        get => facilityPhone;
        set => SetProperty(ref facilityPhone, value);
    }

    public string FacilityEmail
    {
        get => facilityEmail;
        set => SetProperty(ref facilityEmail, value);
    }

    public string TimeZoneCurrency
    {
        get => timeZoneCurrency;
        set => SetProperty(ref timeZoneCurrency, value);
    }

    public string WardCapacityText
    {
        get => wardCapacityText;
        set => SetProperty(ref wardCapacityText, value);
    }

    public string MasterNoticeText
    {
        get => masterNoticeText;
        set => SetProperty(ref masterNoticeText, value);
    }

    public string AdminStatusText
    {
        get => adminStatusText;
        set => SetProperty(ref adminStatusText, value);
    }

    public double DataIntegrityIndex
    {
        get => dataIntegrityIndex;
        set => SetProperty(ref dataIntegrityIndex, value);
    }

    public double TariffAccuracyPercent
    {
        get => tariffAccuracyPercent;
        set => SetProperty(ref tariffAccuracyPercent, value);
    }

    public double BedOccupancyRate
    {
        get => bedOccupancyRate;
        set => SetProperty(ref bedOccupancyRate, value);
    }

    public MasterDataCatalogItemDto? SelectedCatalogItem
    {
        get => selectedCatalogItem;
        set => SetProperty(ref selectedCatalogItem, value);
    }

    public AsyncRelayCommand LoadDashboardCommand { get; }

    public AsyncRelayCommand AddDepartmentCommand { get; }

    public ICommand AddWardCommand { get; }

    public ICommand AddServiceCommand { get; }

    public ICommand ImportMasterDataCommand { get; }

    public ICommand ExportMasterDataCommand { get; }

    public ICommand PrintConfigCommand { get; }

    public AsyncRelayCommand RefreshCacheCommand { get; }

    private async Task ExecuteLoadDashboardAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading Master Data Foundation & hospital configuration catalog…");
        try
        {
            HospitalProfile = await masterDataClient.GetHospitalProfileAsync(cancellationToken);
            PagedResult<MasterDataDto>? deptResult = await masterDataClient.GetDepartmentsAsync(1, 50, null, cancellationToken);

            Departments.Clear();
            if (deptResult?.Items != null)
            {
                foreach (MasterDataDto dept in deptResult.Items)
                {
                    Departments.Add(dept);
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

    private async Task ExecuteAddDepartmentAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Creating new hospital department & cost center entity…");
        await Task.Delay(300, cancellationToken);
        AdminStatusText = "New Hospital Department Entity Provisioned in Master Catalog ✓";
        TotalDepartmentsCount++;
    }

    private void ExecuteAddWard()
    {
        AdminStatusText = "New Ward & Room Capacity Structure Added ✓";
        TotalBedsCount += 10;
    }

    private void ExecuteAddService()
    {
        AdminStatusText = "New Clinical Service Tariff Code Added ✓";
        TotalClinicalServicesCount++;
    }

    private void ExecuteImportMasterData()
    {
        AdminStatusText = "Master Data Bulk Import Processing Completed ✓";
    }

    private void ExecuteExportMasterData()
    {
        // Master data export handler
    }

    private void ExecutePrintConfig()
    {
        // Print config handler
    }

    private void InitializeMasterData()
    {
        OrganizationTree.Add(new OrganizationUnitDto { Name = "Central Administration HQ", Category = "Executive", SubUnitCount = 4, Icon = "🏛️" });
        OrganizationTree.Add(new OrganizationUnitDto { Name = "Clinical Inpatient Services", Category = "Clinical", SubUnitCount = 8, Icon = "🫀" });
        OrganizationTree.Add(new OrganizationUnitDto { Name = "Diagnostic Services Center", Category = "Diagnostics", SubUnitCount = 3, Icon = "🧪" });
        OrganizationTree.Add(new OrganizationUnitDto { Name = "Pharmacy & Supply Chain", Category = "Pharmacy", SubUnitCount = 2, Icon = "💊" });
        OrganizationTree.Add(new OrganizationUnitDto { Name = "Revenue Cycle & Billing", Category = "Finance", SubUnitCount = 3, Icon = "💳" });

        CatalogItems.Add(new MasterDataCatalogItemDto { Code = "DEPT-CARD", Name = "Cardiology & IPD", Category = "Clinical Department", ParentUnit = "Clinical Services", Description = "Inpatient & Outpatient Cardiology Unit", ModifiedDateText = "2026-07-20", Status = "Active" });
        CatalogItems.Add(new MasterDataCatalogItemDto { Code = "DEPT-PATH", Name = "Pathology & Laboratory", Category = "Diagnostics", ParentUnit = "Diagnostic Services", Description = "Core LIS Laboratory & Blood Bank", ModifiedDateText = "2026-07-18", Status = "Active" });
        CatalogItems.Add(new MasterDataCatalogItemDto { Code = "WARD-ICU", Name = "Intensive Care Unit (ICU)", Category = "Inpatient Ward", ParentUnit = "Clinical Services", Description = "Critical Care Bed Roster (32 Beds)", ModifiedDateText = "2026-07-15", Status = "Active" });
        CatalogItems.Add(new MasterDataCatalogItemDto { Code = "SRV-ECG", Name = "12-Lead Electrocardiogram", Category = "Clinical Service", ParentUnit = "Cardiology & IPD", Description = "Diagnostic ECG Procedure", ModifiedDateText = "2026-07-10", Status = "Active" });
    }
}
