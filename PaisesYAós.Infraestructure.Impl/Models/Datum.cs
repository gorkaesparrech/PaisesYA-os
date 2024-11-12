using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PaisesYAños.Infraestructure.Paises.Models.Populationcount;

namespace PaisesYAños.Infraestructure.Paises.Models
{
    public class Datum
    {
        public string country { get; set; }
        public string code { get; set; }
        public string iso3 { get; set; }
        public Populationcount[] populationCounts { get; set; }
    }
}
