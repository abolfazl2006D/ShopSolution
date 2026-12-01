using Shop.Domain.Common;

namespace Shop.Domain.Entities;

public class Coupon : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public int Percent { get; set; }             // 0..100
    public decimal? MaxDiscount { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
    public int? UsageLimit { get; set; }
    public int UsedCount { get; set; } = 0;
}