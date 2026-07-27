using System.Text.Json.Serialization;

namespace CukcukAPIClient.ModelsDetail;

// =============================================================
// Model cho API v1/promotions/{promotionId} (GET) 
// =============================================================

/// <summary>Chi tiết 1 khuyến mại (GET v1/promotions/{promotionId}).</summary>
public class PromotionInfoDetail
{
    // --- Field có trong example JSON ---
    [JsonPropertyName("Id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("Name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("Description")] public string? Description { get; set; }
    [JsonPropertyName("Type")] public int Type { get; set; }
    [JsonPropertyName("FromDate")] public DateTime? FromDate { get; set; }
    [JsonPropertyName("ToDate")] public DateTime? ToDate { get; set; }
    [JsonPropertyName("Monday")] public bool Monday { get; set; }
    [JsonPropertyName("Tuesday")] public bool Tuesday { get; set; }
    [JsonPropertyName("Wednesday")] public bool Wednesday { get; set; }
    [JsonPropertyName("Thursday")] public bool Thursday { get; set; }
    [JsonPropertyName("Friday")] public bool Friday { get; set; }
    [JsonPropertyName("Saturday")] public bool Saturday { get; set; }
    [JsonPropertyName("Sunday")] public bool Sunday { get; set; }
    [JsonPropertyName("DiscountRate")] public decimal? DiscountRate { get; set; }
    [JsonPropertyName("DiscountAmount")] public decimal? DiscountAmount { get; set; }
    [JsonPropertyName("Object")] public int Object { get; set; }
    [JsonPropertyName("ConditionType")] public int ConditionType { get; set; }
    [JsonPropertyName("ApplyType")] public int ApplyType { get; set; }
    [JsonPropertyName("BuyItemCondition")] public int BuyItemCondition { get; set; }
    [JsonPropertyName("GiftItemCondition")] public int GiftItemCondition { get; set; }
    [JsonPropertyName("DiscountItemType")] public int DiscountItemType { get; set; }
    [JsonPropertyName("IsAutoApply")] public bool IsAutoApply { get; set; }
    [JsonPropertyName("IsApplyForNoPromotion")] public bool IsApplyForNoPromotion { get; set; }
    [JsonPropertyName("IsLimitedQuantity")] public bool IsLimitedQuantity { get; set; }
    [JsonPropertyName("LimitedQuantity")] public int LimitedQuantity { get; set; }
    [JsonPropertyName("IsCreated")] public bool IsCreated { get; set; }
    [JsonPropertyName("Details")] public List<PromotionLineDetail>? Details { get; set; }

    // --- Field JSON có nhưng Definition table không liệt kê ---
    [JsonPropertyName("Condition")] public int Condition { get; set; }
    [JsonPropertyName("IsPublish")] public bool IsPublish { get; set; }
    [JsonPropertyName("BranchApply")] public List<PromotionBranchApplyDetail>? BranchApply { get; set; }

    // --- Field doc-only (table có, JSON test chưa trả) ---
    [JsonPropertyName("FromTime")] public DateTime? FromTime { get; set; }
    [JsonPropertyName("ToTime")] public DateTime? ToTime { get; set; }
    [JsonPropertyName("FromTimeAsInt")] public int? FromTimeAsInt { get; set; }
    [JsonPropertyName("ToTimeAsInt")] public int? ToTimeAsInt { get; set; }
    [JsonPropertyName("MemberLevelID")] public string? MemberLevelID { get; set; }
    [JsonPropertyName("CustomerCategoryID")] public string? CustomerCategoryID { get; set; }
    [JsonPropertyName("ConditionAmount")] public decimal? ConditionAmount { get; set; }
    [JsonPropertyName("IsPublishCouponCode")] public bool IsPublishCouponCode { get; set; }
    [JsonPropertyName("Conditions")] public List<PromotionConditionDetail>? Conditions { get; set; }
    [JsonPropertyName("BranchApplies")] public List<PromotionBranchApplyDetail>? BranchApplies { get; set; }
}

/// <summary>1 món/nhóm cần mua để hưởng khuyến mại (dựa vào BuyItemCondition). Doc-only.</summary>
public class PromotionConditionDetail
{
    [JsonPropertyName("ItemId")] public string? ItemId { get; set; }
    [JsonPropertyName("ItemName")] public string? ItemName { get; set; }
    [JsonPropertyName("ItemCode")] public string? ItemCode { get; set; }
    [JsonPropertyName("Quantity")] public decimal Quantity { get; set; }
    [JsonPropertyName("UnitName")] public string? UnitName { get; set; }
}

/// <summary>1 món/nhóm được khuyến mại (Details[]).</summary>
public class PromotionLineDetail
{
    // --- Field có trong example JSON ---
    [JsonPropertyName("ItemCode")] public string? ItemCode { get; set; }
    [JsonPropertyName("ItemName")] public string? ItemName { get; set; }
    [JsonPropertyName("Quantity")] public decimal Quantity { get; set; }
    [JsonPropertyName("UnitName")] public string? UnitName { get; set; }
    [JsonPropertyName("DiscountRate")] public decimal DiscountRate { get; set; }
    [JsonPropertyName("DiscountAmount")] public decimal DiscountAmount { get; set; }
    [JsonPropertyName("Amount")] public decimal Amount { get; set; }

    // --- Field JSON có nhưng Definition table không liệt kê ---
    [JsonPropertyName("ItemType")] public int ItemType { get; set; }

    // --- Field doc-only (table có, JSON test chưa trả) ---
    [JsonPropertyName("ItemId")] public string? ItemId { get; set; }
}

/// <summary>1 chi nhánh áp dụng khuyến mại (BranchApply[]).</summary>
public class PromotionBranchApplyDetail
{
    [JsonPropertyName("Id")] public string? Id { get; set; }
    [JsonPropertyName("Code")] public string? Code { get; set; }
    [JsonPropertyName("Name")] public string? Name { get; set; }
}
