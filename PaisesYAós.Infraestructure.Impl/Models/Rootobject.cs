using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static PaisesYAños.Infraestructure.Paises.Models.Datum;

namespace PaisesYAños.Infraestructure.Paises.Models
{
    public class Rootobject
    {
        [JsonPropertyName("error")]
        public bool error { get; set; }
        [JsonPropertyName("msg")]
        public string msg { get; set; }
        [JsonPropertyName("data")]
        public Datum[] data { get; set; }
    }
}
