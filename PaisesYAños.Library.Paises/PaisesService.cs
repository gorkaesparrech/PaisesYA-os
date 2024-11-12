using PaisesYAños.Domain;
using PaisesYAños.Infraestructure.Paises;
using PaisesYAños.Library.Impl;
using PaisesYAños.Library.Impl.DTOs;
using PaisesYAños.XCutting;

namespace PaisesYAños.Library.Paises
{
    public class PaisesService : IPaisesService
    {
        private readonly IPaisesRepository _paisesRepository;
        public PaisesService(IPaisesRepository paisesRepository)
        {
            _paisesRepository = paisesRepository;
        }

        public async Task<DatosErroresDto> BuscarPaisesAsync(char initLetter, int year)
        {
            DatosErroresDto datosErrores = new();
            
            List<PaisesModel> paisModel = await _paisesRepository.BuscarPaisPorAño(initLetter, year);

            if (paisModel == null || !paisModel.Any())
            {
                datosErrores.erroresDto = new();
                datosErrores.paisesDto = null;
                datosErrores?.erroresDto?.ErrorCodes.Add((int)PaisesErrorList.AñoInvalido);
                return datosErrores;
            }

            var paisesFiltrados = paisModel.Where(p => p.ValidarFecha(year)).ToList();

            if (!paisesFiltrados.Any())
            {
                datosErrores.erroresDto = new();
                datosErrores.paisesDto = null;
                datosErrores?.erroresDto?.ErrorCodes.Add((int)PaisesErrorList.CaracterInvalido);
                return datosErrores;
            }

            List<PaisesDto> paisesDtoList = paisesFiltrados.Select(pais => new PaisesDto
            {
                paisName = pais.paisName?.FirstOrDefault(),
                numPoblacion = pais.numPoblacion.FirstOrDefault(),
                añoPais = pais.añoPais.FirstOrDefault()
            }).ToList();

            datosErrores = new()
            {
                paisesDto = paisesDtoList,
                erroresDto = null
            };

            return datosErrores;
        }
    }
}
