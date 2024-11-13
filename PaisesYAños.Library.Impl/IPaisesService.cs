using PaisesYAños.Domain;
using PaisesYAños.Library.Impl.DTOs;

namespace PaisesYAños.Library.Impl
{
    public interface IPaisesService
    {
        public DatosErroresDto BuscarPaisesAsync(char initLetter, int year);
    }
}
