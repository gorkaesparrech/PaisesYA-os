using System.ComponentModel.DataAnnotations;

namespace PaisesYAños.Domain
{
    public class PaisesModel
    {
        [Required]
        public List<string?>? paisName {  get; set; }
        public List<long> numPoblacion {  get; set; }
        public List<int> añoPais {  get; set; }

        public bool ValidarFecha(int añoAValidar)
        {
            if (añoAValidar > 1961 && añoAValidar < 2018)
                return true;

            else
                return false;
        }

        public List<PaisesModel> GetPaises(char initLetter, int yearSelected, PaisesModel paises)
        {
            List<PaisesModel> nuevaLista = new();
            for (int i=0; i<paises.añoPais.Count; i++)
            {
                for (int p=0; p<paises.paisName?.Count; p++)
                {
                    if (paises.añoPais[i] == yearSelected && paises.paisName[p]?.StartsWith(initLetter.ToString(), StringComparison.OrdinalIgnoreCase) == true)
                    {
                        var nuevoPais = new PaisesModel
                        {
                            paisName = new List<string?> { paises.paisName[p] },
                            numPoblacion = new List<long> { paises.numPoblacion[i] },
                            añoPais = new List<int> { paises.añoPais[i] }
                        };

                        nuevaLista.Add(nuevoPais);
                    }
                }
            }
            return nuevaLista;
        }
    }
}
