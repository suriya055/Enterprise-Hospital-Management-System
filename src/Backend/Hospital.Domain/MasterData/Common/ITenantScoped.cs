namespace Hospital.Domain.MasterData.Common;

public interface ITenantScoped
{
    Guid? TenantId { get; }
}
