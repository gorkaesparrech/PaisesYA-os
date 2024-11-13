using System.ComponentModel.DataAnnotations;

namespace PaisesYAños.Domain
{
    public class PaisesModel
    {
        [Required]
        public string? paisName {  get; set; }
        public long numPoblacion {  get; set; }
        public int añoPais {  get; set; }

        public bool ValidarFecha(int añoAValidar)
        {
            if (añoAValidar > 1961 && añoAValidar < 2018)
                return true;

            else
                return false;
        }
    }
}
