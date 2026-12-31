using Volo.Abp.Domain.Entities;

namespace BeniceSoft.Abp.Ddd.Application.Contracts;

public abstract class BeniceSoftEditableRes : BeniceSoftAuditedDto, IHasConcurrencyStamp
{
    public string ConcurrencyStamp { get; set; } = string.Empty;
}
