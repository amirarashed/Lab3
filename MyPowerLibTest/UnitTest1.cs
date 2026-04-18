using Xunit;
using MyPowerLib;

namespace MyPowerLibTest
{
    public class UnitTest1
    {
        [Fact]
        public void TestPower()
        {
            Assert.Equal(8, Power.MyPow(2, 3));
        }

        [Fact]
        public void TestPowerChain()
        {
            double result = Power.MyPow(Power.MyPow(2, 3), 4);
            Assert.Equal(4096, result);
        }
    }
}