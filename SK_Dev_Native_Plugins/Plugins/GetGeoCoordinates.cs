using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.SemanticKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_Dev_Native_Plugins.Plugins
{
    public class GetGeoCoordinates
    {
        private string _apiKey;

        public GetGeoCoordinates()
        {
            _apiKey = "693c857421dad415404149rzhf092f2";
        }

        //what is the corredinates for the Dallas,tx
        [KernelFunction("geocode_address")]
        [Description("get the latitude and longitude for an address")]
        [return: Description("JSON object containing lat and lon values for the supplied address that matches or null if not found.")]
        public async Task<string?> GeocodeAddressAsync(string address)
        {
             HttpClient httpClient =new HttpClient();
            var response = await httpClient.GetStringAsync($"https://geocode.maps.co/search?q={address}&api_key={_apiKey}");

            using var doc = System.Text.Json.JsonDocument.Parse(response);
            var root = doc.RootElement;
            if (root.ValueKind != System.Text.Json.JsonValueKind.Array || root.GetArrayLength() == 0)
                return null;

            var first = root[0];
            if (first.TryGetProperty("lat", out var latProp) && first.TryGetProperty("lon", out var lonProp))
            {
                var result = new
                {
                    lat = latProp.GetString(),
                    lon = lonProp.GetString()
                };
                return System.Text.Json.JsonSerializer.Serialize(result);
            }
            return null;
        }
    }
}
