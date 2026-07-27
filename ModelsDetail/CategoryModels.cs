using System.Text.Json.Serialization;

namespace CukcukAPIClient.ModelsDetail;

// =============================================================
// Model cho API v1/categories/list (GET) - danh sách nhóm thực đơn dạng phẳng.
// GET, tham số includeInactive nằm trên query string, KHÔNG body.
// Data trả về là Array<InventoryItemCategory>.
// =============================================================

/// <summary>1 nhóm thực đơn (danh mục món ăn).</summary>
public class InventoryItemCategory
{
    [JsonPropertyName("Id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("Code")] public string? Code { get; set; }
    [JsonPropertyName("Name")] public string? Name { get; set; }
    [JsonPropertyName("Description")] public string? Description { get; set; }

    /// <summary>True - là nhóm con, false - là nhóm cha cấp cao nhất.</summary>
    [JsonPropertyName("IsLeaf")] public bool IsLeaf { get; set; }

    /// <summary>Loại nhóm. CÓ trong response thật (vd = 2) nhưng doc KHÔNG liệt kê.</summary>
    [JsonPropertyName("CategoryType")] public int CategoryType { get; set; }

    /// <summary>Số thứ tự cấp bậc của nhóm (cấp 1..9).</summary>
    [JsonPropertyName("Grade")] public int Grade { get; set; }

    /// <summary>True - ngừng kinh doanh, false - đang kinh doanh.</summary>
    [JsonPropertyName("Inactive")] public bool Inactive { get; set; }
}
