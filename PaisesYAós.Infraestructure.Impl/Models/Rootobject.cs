using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PaisesYAños.Infraestructure.Paises.Models.Datum;

namespace PaisesYAños.Infraestructure.Paises.Models
{
    public class Rootobject
    {
        public bool error { get; set; }
        public string msg { get; set; }
        public Datum[] data { get; set; }
    }
}
