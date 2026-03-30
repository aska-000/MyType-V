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
            var volume = new Volume(10, MeasureType.cbm);
            Assert.AreEqual("10 куб.м.", volume.Verbose());

            volume = new Volume(10, MeasureType.ml);
            Assert.AreEqual("10 мл.", volume.Verbose());

            volume = new Volume(10, MeasureType.l);
            Assert.AreEqual("10 л.", volume.Verbose());

            volume = new Volume(10, MeasureType.bbl);
            Assert.AreEqual("10 барр.", volume.Verbose());
        }

        [Test]
        public void AddNumberTest()
        {
            var volume = new Volume(1, MeasureType.l);
            volume = volume + 4.25;
            Assert.AreEqual("5.25 л.", volume.Verbose());
        }
    }
}
