using PaisesYAños.Domain;

namespace PaisesYAños.Testing
{
    public class UnitTestingDomain
    {
        [Fact]
        public void Test1()
        {
            //arrange
            PaisesModel paisModel = new PaisesModel();

            //act
            bool result = paisModel.ValidarFecha(1900);

            //assert
            Assert.False(result);
        }

        [Fact]
        public void Test2()
        {
            //arrange
            PaisesModel paisModel = new PaisesModel()
            {
                paisName = new List<string> { "España", "Italia", "Francia" },
                añoPais = new List<int> { 1999, 2000 },
                numPoblacion = new List<long> { 20021321, 32321321 }
            };

            //act
            bool result = paisModel.ValidarFecha(1999);

            //assert
            Assert.False(result);
        }
    }
}
