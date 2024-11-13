using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PaisesYAños.Infraestructure.Paises.Models
{
    public class Populationcount
    {
        [JsonPropertyName("year")]
        public int year { get; set; }
        [JsonPropertyName("value")]
        public long value { get; set; }
    }
}
