using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaisesYAños.Library.Impl.DTOs
{
    public class DatosErroresDto
    {
        public List<PaisesDto?>? paisesDto {  get; set; }
        public ErroresDto? erroresDto { get; set; }
    }
}
