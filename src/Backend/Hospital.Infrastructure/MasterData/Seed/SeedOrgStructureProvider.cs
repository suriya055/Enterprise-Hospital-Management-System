using Hospital.Domain.MasterData.Organization;

namespace Hospital.Infrastructure.MasterData.Seed;

public static class SeedOrgStructureProvider
{
    public static HospitalProfile GetDefaultHospitalProfile()
    {
        return new HospitalProfile(
            code: "HOSP_MAIN",
            name: "Central Enterprise Hospital",
            description: "Primary Multi-Specialty Tertiary Care & Research Hospital",
            registrationNumber: "REG-2026-001982",
            licenseNumber: "LIC-HOSP-99218",
            taxId: "TAX-88219012",
            email: "info@centralhospital.org",
            phone: "+1-800-555-0199",
            website: "https://centralhospital.org",
            timeZone: "UTC",
            currencyCode: "USD",
            operationalStatus: "OPERATIONAL");
    }

    public static List<Building> GetSeedBuildings()
    {
        return
        [
            new Building("BLD_MAIN", "Main Clinical Tower", "Primary inpatient & emergency building", 1),
            new Building("BLD_OPD", "Outpatient Pavilion", "Specialty consultation clinics", 2),
            new Building("BLD_DIAGNOSTICS", "Diagnostic & Lab Wing", "Imaging and central pathology labs", 3),
        ];
    }

    public static List<Department> GetSeedDepartments()
    {
        return
        [
            new Department("DEP_CARDIOLOGY", "Cardiology", "Cardiovascular care and cath lab", null, 1),
            new Department("DEP_NEUROLOGY", "Neurology & Neurosurgery", "Brain, spine, and nerve disorders", null, 2),
            new Department("DEP_PEDIATRICS", "Pediatrics", "Infant, child, and adolescent medicine", null, 3),
            new Department("DEP_ORTHOPEDICS", "Orthopedics & Joint Care", "Bone and joint surgery", null, 4),
            new Department("DEP_EMERGENCY", "Emergency Medicine", "24/7 Trauma and acute care", null, 5),
            new Department("DEP_ICU", "Intensive Care Unit (ICU)", "Critical care and organ support", null, 6),
            new Department("DEP_RADIOLOGY", "Radiology & Imaging", "X-Ray, CT, MRI, Ultrasound", null, 7),
            new Department("DEP_PATHOLOGY", "Central Pathology Lab", "Blood, tissue, and clinical microbiology", null, 8),
            new Department("DEP_PHARMACY", "Central Pharmacy", "Inpatient and outpatient medication dispensing", null, 9),
        ];
    }
}
