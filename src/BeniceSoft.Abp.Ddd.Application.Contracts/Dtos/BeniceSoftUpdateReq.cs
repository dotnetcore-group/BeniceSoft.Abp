using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities;

namespace BeniceSoft.Abp.Ddd.Application.Contracts.Dtos;

public abstract class BeniceSoftUpdateReq : IHasConcurrencyStamp
{
    [Required]
    public string ConcurrencyStamp { get; set; } = string.Empty;
}
