using Shared.Models;
using Shared.Models.UIComponentModels;

namespace NYK_Blazor_Frontend.Services
{
    public class EntityApiService(HttpClient http)
    {
        public async Task<List<Dictionary<string, object?>>> ListAsync(ModuleDefinition module)
        {
            var payload = new
            {
                Mode = module.Cruds.List
            };
            var res = await http.PostAsJsonAsync(module.Endpoint, payload);
            var rows = await res.Content.ReadFromJsonAsync<List<Dictionary<string, object>>>();

            return rows;
        }

    }
}
