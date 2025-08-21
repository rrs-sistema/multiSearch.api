using System.Text.Json;

public class SearchService
{
    private readonly string _dataPath;

    public SearchService(IWebHostEnvironment env)
    {
        // Sobe um nível porque os JSON estão fora da pasta MultiSearch.Api
        _dataPath = Path.Combine(env.ContentRootPath, "..", "Data");
    }

    public async Task<Dictionary<string, object>> SearchAsync(string query)
    {
        var results = new Dictionary<string, object>();

        results["materials"] = await SearchFileAsync("materials.json", query);
        results["salesOrders"] = await SearchFileAsync("sales_orders.json", query);
        results["purchaseOrders"] = await SearchFileAsync("purchase_orders.json", query);
        results["equipments"] = await SearchFileAsync("equipments.json", query);
        results["workforce"] = await SearchFileAsync("workforce.json", query);

        return results;
    }

    private async Task<List<object>> SearchFileAsync(string fileName, string query)
    {
        var filePath = Path.Combine(_dataPath, fileName);
        if (!File.Exists(filePath)) return new List<object>();

        var json = await File.ReadAllTextAsync(filePath);
        var items = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(json);

        return items?
            .Where(item => item.Values.Any(v =>
                v != null &&
                v.ToString()!.Contains(query, StringComparison.OrdinalIgnoreCase)))
            .Cast<object>()
            .ToList()
            ?? new List<object>();
    }
}
