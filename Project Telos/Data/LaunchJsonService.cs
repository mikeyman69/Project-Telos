using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Project_Telos.Models;

namespace Project_Telos.Data;

internal class ApiService
{
    public async Task<List<launchJsonItem>> GetAsync(JsonDocument jsonDocument)
    {
        if (jsonDocument is null)
            return new List<launchJsonItem>();

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var json = jsonDocument.RootElement.GetRawText();
                var items = JsonSerializer.Deserialize<List<launchJsonItem>>(json, options);
                return items ?? new List<launchJsonItem>();
            }
            catch
            {
                return new List<launchJsonItem>();
            }
        }
    }

