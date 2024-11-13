using PaisesYAños.Domain;
using PaisesYAños.Infraestructure;
using PaisesYAños.Infraestructure.Paises;
using PaisesYAños.Infraestructure.Paises.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaisesYAños.Infraestructure.Impl
{
    public class PaisesRepository : IPaisesRepository
    {
        public async Task<List<Datum>?> BuscarPaises()
        {
            using HttpClient client = new();
            HttpResponseMessage data = await client.GetAsync("https://countriesnow.space/api/v0.1/countries/population");
            string dataAsString = await data.Content.ReadAsStringAsync();
            Rootobject? dataDeserialized = JsonSerializer.Deserialize<Rootobject>(dataAsString);
            if (data == null)
            {
                return null;
            }
            List<Datum>? result = dataDeserialized.data.ToList();
            return result;
        }
    }
}
