using System.Text.Json.Serialization;

namespace CukcukAPIClient.ModelsDetail;

// =============================================================
// Model cho API v1/tables/{branchID} (GET) - danh sách bàn theo chi nhánh.
// GET, branchID nằm trên URL (bắt buộc), KHÔNG body.
// Data trả về là 1 OBJECT BranchTables (không phải mảng).
// =============================================================

/// <summary>Sơ đồ bàn của 1 chi nhánh.</summary>
public class BranchTables
{
    /// <summary>Danh sách các bàn trong chi nhánh.</summary>
    [JsonPropertyName("ListTable")] public List<MapObject> ListTable { get; set; } = new();

    /// <summary>Thiết lập có cho phép nhiều order trên 1 bàn của chi nhánh hay không.</summary>
    [JsonPropertyName("AllowMergeTable")] public int AllowMergeTable { get; set; }
}

/// <summary>1 bàn trong sơ đồ chi nhánh.</summary>
public class MapObject
{
    [JsonPropertyName("MapObjectID")] public string MapObjectID { get; set; } = string.Empty;
    [JsonPropertyName("MapObjectName")] public string? MapObjectName { get; set; }
    [JsonPropertyName("AreaID")] public string? AreaID { get; set; }
    [JsonPropertyName("AreaName")] public string? AreaName { get; set; }

    /// <summary>True - bàn đang sẵn sàng (không có ai ngồi).</summary>
    [JsonPropertyName("IsAvailable")] public bool IsAvailable { get; set; }
}
