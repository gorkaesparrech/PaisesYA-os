using PaisesYAños.Domain;
using PaisesYAños.Infraestructure.Paises;
using PaisesYAños.Infraestructure.Paises.Models;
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

        public DatosErroresDto BuscarPaisesAsync(char initLetter, int year)
        {
            DatosErroresDto datosErrores = new();

            Task<List<Datum>> paisEntity = _paisesRepository.BuscarPaises();

            if (paisEntity is null || paisEntity.Result is null)
            {
                datosErrores.erroresDto = new();
                datosErrores.paisesDto = null;
                datosErrores.erroresDto?.ErrorCodes.Add((int)PaisesErrorList.ErrorDeBaseDeDatos);
                return datosErrores;
            }

            PaisesModel paisesModelValidation = new();
            if (paisesModelValidation.ValidarFecha(year))
            {
                datosErrores.erroresDto = new();
                datosErrores.paisesDto = null;
                datosErrores.erroresDto?.ErrorCodes.Add((int)PaisesErrorList.AñoInvalido);
                return datosErrores;
            }

            PaisesListModel paisesList = new()
            {
                Paises = new()
            };

            foreach (Datum datum in paisEntity.Result)
            {
                paisesList.Paises.Add(
                    new PaisesModel()
                    {
                        paisName = datum.pais,
                        añoPais = year,
                        //A las listas se les pueden hacer Where, first, select, etc. el ??0 es bueno ponerlo siempre
                        numPoblacion = datum.populationCounts.Where(x => x.year == year).FirstOrDefault()?.value ?? 0,
                    });
            }

            List<PaisesModel>? listaPaisesFiltrados = paisesList.GetCountriesStartingByWithYear(initLetter, year);
            if(listaPaisesFiltrados is null)
            {
                datosErrores.erroresDto = new();
                datosErrores.paisesDto = null;
                datosErrores.erroresDto?.ErrorCodes.Add((int)PaisesErrorList.CaracterInvalido);
                return datosErrores;
            }

            datosErrores.paisesDto = new();
            foreach (PaisesModel paisesModel in listaPaisesFiltrados)
            {
                datosErrores.paisesDto.Add(new()
                {
                    paisName = paisesModel.paisName,
                    añoPais = paisesModel.añoPais,
                    numPoblacion = paisesModel.numPoblacion
                });
            }

            return datosErrores;
        }
    }
}
