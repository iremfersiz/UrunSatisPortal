namespace UrunSatis.Web.Models;

public class ApiSettings
{
    public const string SectionName = "ApiSettings";

    /// <summary>Örn. https://localhost:7296 — API çalışırken bu adres güncellenmeli.</summary>
    public string BaseUrl { get; set; } = string.Empty;
}
