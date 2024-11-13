using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static PaisesYAños.Infraestructure.Paises.Models.Populationcount;

namespace PaisesYAños.Infraestructure.Paises.Models
{
    public class Datum
    {
        [JsonPropertyName("country")]
        public string pais { get; set; }
        [JsonPropertyName("code")]
        public string code { get; set; }
        [JsonPropertyName("iso3")]
        public string iso3 { get; set; }
        [JsonPropertyName("populationCounts")]
        public Populationcount[] populationCounts { get; set; }
    }
}
