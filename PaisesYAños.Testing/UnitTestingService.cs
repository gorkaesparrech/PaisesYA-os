using Moq;
using PaisesYAños.Library.Impl;
using PaisesYAños.Library.Impl.DTOs;

namespace PaisesYAños.Testing
{
    public class UnitTestingService
    {

        Mock<IPaisesService> mockPaisesService = new();

        [Fact]
        public void Test1()
        {
            //Arrange
            var PaisesDtoList = new List<PaisesDto>
            {
                new PaisesDto
                {
                    paisName ="Francia",
                    numPoblacion= 2909021,
                    añoPais = 1950
                },
                new PaisesDto
                {
                    paisName ="España",
                    numPoblacion= 21993213,
                    añoPais = 2001
                }
            };

            var ErrorDto = new ErroresDto
            {
                ErrorCodes = null
            };

            mockPaisesService
                .Setup(x => x.BuscarPaisesAsync(It.IsAny<char>(), It.IsAny<int>()))
                .ReturnsAsync(new DatosErroresDto
                {
                    paisesDto = PaisesDtoList,
                    erroresDto = null
                });

            //act
            var result = mockPaisesService.Object.BuscarPaisesAsync('E', 2001).Result;

            //assert
            Assert.NotNull(result);
            Assert.Equal("España", result.paisesDto[1].paisName);
        }

        [Fact]
        public void Test2()
        {
            //Arrange
            var PaisesDtoList = new List<PaisesDto>
            {
                new PaisesDto
                {
                    paisName ="Francia",
                    numPoblacion= 2909021,
                    añoPais = 1950
                },
                new PaisesDto
                {
                    paisName ="España",
                    numPoblacion= 21993213,
                    añoPais = 2001
                }
            };

            var ErrorDto = new ErroresDto
            {
                ErrorCodes = new List<int> { 1 , 2 }
            };

            mockPaisesService
                .Setup(x => x.BuscarPaisesAsync(It.IsAny<char>(), It.IsAny<int>()))
                .ReturnsAsync(new DatosErroresDto
                {
                    paisesDto = null,
                    erroresDto = ErrorDto
                });

            //act
            var result = mockPaisesService.Object.BuscarPaisesAsync('Z', 2001).Result;

            //assert
            Assert.NotNull(result);
            Assert.NotEqual(2, result.erroresDto?.ErrorCodes?.First());
        }

    }
}