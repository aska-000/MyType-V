using System.ComponentModel.DataAnnotations;
using WinFormsApp4;

namespace TestProject1
{
    public class VolumeTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void VerboseTest()
        {
            var volume = new Volume(10, "l");
            Assert.AreEqual("10 l", volume.Verbose());
        }
    }
}
