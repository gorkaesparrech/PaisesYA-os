using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaisesYAños.Library.Impl;
using PaisesYAños.Library.Impl.DTOs;
using PaisesYAños.XCutting;

namespace PaisesYAños.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaisesController : ControllerBase
    {
        private readonly IPaisesService _paisesService;

        public PaisesController(IPaisesService paisesService)
        {
            _paisesService = paisesService;
        }

        #region GetPaises
        [HttpGet("GetPaises")]
        public async Task<ActionResult> GetPaises(char initLetter, int year)
        {
            DatosErroresDto paisesDtos = await _paisesService.BuscarPaisesAsync(initLetter, year);
            if (paisesDtos.paisesDto == null)
            {
                return (PaisesErrorList)paisesDtos.erroresDto.ErrorCodes.First() switch
                {
                    PaisesErrorList.AñoInvalido => StatusCode(StatusCodes.Status500InternalServerError, "El año no es válido, ha de ser un año entre: 1961 y 2018"),
                    PaisesErrorList.CaracterInvalido=> StatusCode(StatusCodes.Status500InternalServerError, "Ha de introducir el primer cáracter de un país, no puede introducir números ni palabras enteras"),
                    _ => StatusCode(StatusCodes.Status500InternalServerError, "Unknown error")
                };
            }

            else
                return StatusCode(StatusCodes.Status200OK, paisesDtos.paisesDto);
        }

        #endregion
    }
}
