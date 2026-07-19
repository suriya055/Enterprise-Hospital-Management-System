using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.MasterData.Financial;

public sealed class PaymentMethod : MasterEntity
{
    private PaymentMethod()
    {
    }

    public PaymentMethod(
        string code,
        string name,
        string description,
        bool requiresTransactionRef = false,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        RequiresTransactionRef = requiresTransactionRef;
    }

    public bool RequiresTransactionRef { get; private set; }
}

public sealed class TaxCategory : MasterEntity
{
    private TaxCategory()
    {
    }

    public TaxCategory(
        string code,
        string name,
        string description,
        decimal taxPercentage = 0m,
        int displayOrder = 0,
        Guid? tenantId = null,
        DateTimeOffset? effectiveFrom = null,
        DateTimeOffset? effectiveTo = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId, effectiveFrom, effectiveTo)
    {
        TaxPercentage = taxPercentage;
    }

    public decimal TaxPercentage { get; private set; }
}

public sealed class InsuranceCompany : MasterEntity
{
    private InsuranceCompany()
    {
        PayerCode = string.Empty;
        ContactEmail = string.Empty;
        ContactPhone = string.Empty;
    }

    public InsuranceCompany(
        string code,
        string name,
        string description,
        string payerCode,
        string contactEmail,
        string contactPhone,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        PayerCode = payerCode?.Trim() ?? string.Empty;
        ContactEmail = contactEmail?.Trim() ?? string.Empty;
        ContactPhone = contactPhone?.Trim() ?? string.Empty;
    }

    public string PayerCode { get; private set; }

    public string ContactEmail { get; private set; }

    public string ContactPhone { get; private set; }
}

public sealed class InsurancePlan : MasterEntity
{
    private InsurancePlan()
    {
    }

    public InsurancePlan(
        string code,
        string name,
        string description,
        Guid insuranceCompanyId,
        decimal coveragePercentage = 80m,
        decimal maxCoverageAmount = 10000m,
        int displayOrder = 0,
        Guid? tenantId = null,
        DateTimeOffset? effectiveFrom = null,
        DateTimeOffset? effectiveTo = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId, effectiveFrom, effectiveTo)
    {
        InsuranceCompanyId = insuranceCompanyId;
        CoveragePercentage = coveragePercentage;
        MaxCoverageAmount = maxCoverageAmount;
    }

    public Guid InsuranceCompanyId { get; private set; }

    public decimal CoveragePercentage { get; private set; }

    public decimal MaxCoverageAmount { get; private set; }
}

public sealed class BillingCategory : MasterEntity
{
    private BillingCategory()
    {
    }

    public BillingCategory(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null,
        DateTimeOffset? effectiveFrom = null,
        DateTimeOffset? effectiveTo = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId, effectiveFrom, effectiveTo)
    {
    }
}
