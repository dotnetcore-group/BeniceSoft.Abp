using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;

namespace BeniceSoft.Abp.Ddd.Domain.Entity;

[Serializable]
public abstract class BeniceSoftAuditedAggregateRoot : BasicAggregateRoot, IBeniceSoftAudited, IHasConcurrencyStamp
{
    public virtual DateTimeOffset CreationTime { get; protected set; }
    public virtual long CreatorId { get; protected set; }
    public virtual string CreatorName { get; protected set; } = string.Empty;
    public virtual DateTimeOffset? LastModificationTime { get; protected set; }
    public virtual long? LastModifierId { get; protected set; }
    public virtual string? LastModifierName { get; protected set; }

    [DisableAuditing]
    public virtual string ConcurrencyStamp { get; set; } = Guid.NewGuid().ToString("N");
}

[Serializable]
public abstract class BeniceSoftAuditedAggregateRoot<TKey> : BasicAggregateRoot<TKey>, IBeniceSoftAudited, IHasConcurrencyStamp
{
    public virtual DateTimeOffset CreationTime { get; protected set; }
    public virtual long CreatorId { get; protected set; }
    public virtual string CreatorName { get; protected set; } = string.Empty;
    public virtual DateTimeOffset? LastModificationTime { get; protected set; }
    public virtual long? LastModifierId { get; protected set; }
    public virtual string? LastModifierName { get; protected set; }

    [DisableAuditing]
    public virtual string ConcurrencyStamp { get; set; } = Guid.NewGuid().ToString("N");
}