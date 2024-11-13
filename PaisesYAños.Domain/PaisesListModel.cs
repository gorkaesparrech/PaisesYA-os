using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaisesYAños.Domain
{
    public class PaisesListModel
    {
        public List<PaisesModel>? Paises;

        public List<PaisesModel>? GetCountriesStartingByWithYear(char initLetter, int year)
        {
            return Paises?.Where(x => x.paisName.StartsWith(initLetter)).ToList();
        }
    }
}
