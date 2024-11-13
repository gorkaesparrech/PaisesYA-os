using PaisesYAños.Domain;
using PaisesYAños.Infraestructure.Paises.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaisesYAños.Infraestructure.Paises
{
    public interface IPaisesRepository
    {
        public Task<List<Datum>> BuscarPaises();
    }
}
