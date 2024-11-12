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
        public async Task<List<PaisesModel>> BuscarPaisPorAño(char initLetter, int year)
        {
            PaisesModel domainModel;
            using HttpClient client = new();

            HttpResponseMessage data = await client.GetAsync("https://countriesnow.space/api/v0.1/countries/population");
            string dataAsString = await data.Content.ReadAsStringAsync();
            Rootobject? dataDeserialized = JsonSerializer.Deserialize<Rootobject>(dataAsString);

            //Guardado de datos de la Api en el modelo Paises
            domainModel = new()
            {
                paisName = dataDeserialized?.data?.Select(x => x.country).ToList(),
                numPoblacion = dataDeserialized?.data?.SelectMany(x => x.populationCounts).Select(z => z.value).ToList(),
                añoPais = dataDeserialized?.data?.SelectMany(x => x.populationCounts).Select(y => y.year).ToList()
            };

            var results = new List<ValidationResult>();
            var context = new ValidationContext(domainModel, null, null);
            if (!Validator.TryValidateObject(domainModel, context, results))
            {
                return null;
            }

            List<PaisesModel> result = domainModel.GetPaises(initLetter, year, domainModel).ToList();
            return result;
        }
    }
}
