using Xunit;
using MyRootLib;

namespace MyRootLibTest
{
    public class UnitTest1
    {
        [Fact]
        public void TestSquareRootOf4()
        {
            Assert.Equal(2, Root.MyRoot(4));
        }

        [Fact]
        public void TestSquareRootOf9()
        {
            Assert.Equal(3, Root.MyRoot(9));
        }
    }
}