using System.Text.Json.Serialization;
using CukcukAPIClient.Models;

namespace CukcukAPIClient.ModelsDetail;

// =============================================================
// Model cho API v1/inventoryitems/detail/{id} (GET)
// =============================================================
public class InventoryItemDetail : InventoryItem
{
    /// <summary>Có phải combo tự chọn không.</summary>
    [JsonPropertyName("IsCustomCombo")] public bool IsCustomCombo { get; set; }

    /// <summary>Danh sách món con (dùng khi ItemType là combo). Rỗng với món thường.
    /// Doc: Children kiểu InventoryItem (đệ quy) → dùng InventoryItemDetail để giữ field lồng.</summary>
    [JsonPropertyName("Children")] public List<InventoryItemDetail>? Children { get; set; }

    /// <summary>Danh sách nhóm "sở thích phục vụ" / topping (ví dụ: cốc to +3000).</summary>
    [JsonPropertyName("AdditionCategories")] public List<InventoryItemAdditionCategory>? AdditionCategories { get; set; }

    [JsonPropertyName("GroupQuantity")] public int GroupQuantity { get; set; }

    [JsonPropertyName("Quantity")] public decimal Quantity { get; set; }

    [JsonPropertyName("ImageType")] public int ImageType { get; set; }
}

/// <summary>Nhóm sở thích phục vụ của món ăn.</summary>
public class InventoryItemAdditionCategory
{
    [JsonPropertyName("Id")] public string? Id { get; set; }
    [JsonPropertyName("Name")] public string? Name { get; set; }
    [JsonPropertyName("Additions")] public List<InventoryItemAddition>? Additions { get; set; }
}

/// <summary>1 lựa chọn sở thích phục vụ (topping).</summary>
public class InventoryItemAddition
{
    // Doc mâu thuẫn: bảng định nghĩa ghi 'Id', JSON ví dụ trả 'AdditionId'.
    // Chưa test được nên map cả hai, API trả tên nào thì trúng tên đó.
    [JsonPropertyName("Id")] public string? Id { get; set; }
    [JsonPropertyName("AdditionId")] public string? AdditionId { get; set; }
    [JsonPropertyName("Description")] public string? Description { get; set; }
    [JsonPropertyName("Price")] public decimal Price { get; set; }
    [JsonPropertyName("InActive")] public bool InActive { get; set; }
}
