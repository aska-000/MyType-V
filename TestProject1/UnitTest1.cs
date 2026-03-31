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
            Assert.AreEqual(new Volume(5.25, MeasureType.cbm), volume.To(MeasureType.cbm));
        }

        [Test]
        public void SubNumberTest()
        {
            var volume = new Volume(3, MeasureType.l);
            volume = volume - 1.75;
            Assert.AreEqual(new Volume(1.25, MeasureType.cbm), volume.To(MeasureType.cbm));
        }

        [Test]
        public void MulByNumberTest()
        {
            var volume = new Volume(3, MeasureType.l);
            volume = volume * 3;
            Assert.AreEqual(new Volume(9, MeasureType.cbm), volume.To(MeasureType.cbm));
        }

        [Test]
        public void DivByNumberTest()
        {
            var volume = new Volume(3, MeasureType.l);
            volume = volume / 3;
            Assert.AreEqual(new Volume(1, MeasureType.cbm), volume.To(MeasureType.cbm));
        }

        [Test]
        public void CbmToAnyTest()
        {
            Volume volume;

            volume = new Volume(1, MeasureType.cbm);
            Assert.AreEqual(new Volume(1000, MeasureType.cbm), volume.To(MeasureType.cbm));

            volume = new Volume(1, MeasureType.cbm);
            Assert.AreEqual(new Volume(1000000, MeasureType.cbm), volume.To(MeasureType.cbm));

            volume = new Volume(1, MeasureType.cbm);
            Assert.AreEqual(new Volume(6.289822438312567, MeasureType.cbm), volume.To(MeasureType.cbm));
        }

        [Test]
        public void AnyToCbmTest()
        {
            Volume volume;

            volume = new Volume(1000, MeasureType.l);
            Assert.AreEqual(new Volume(1, MeasureType.cbm), volume.To(MeasureType.cbm));

            volume = new Volume(1000000, MeasureType.ml);
            Assert.AreEqual(new Volume(1, MeasureType.cbm), volume.To(MeasureType.cbm));

            volume = new Volume(1, MeasureType.bbl);
            Assert.AreEqual(new Volume(0.158987, MeasureType.cbm), volume.To(MeasureType.cbm));
        }

        [Test]
        public void AddSubDifferentTypesTest()
        {
            var l = new Volume(100, MeasureType.l);
            var cbm = new Volume(1, MeasureType.cbm);

            Assert.AreEqual(new Volume(1100, MeasureType.cbm), (l + cbm));
            Assert.AreEqual(new Volume(1.1, MeasureType.cbm), (cbm + l));

            Assert.AreEqual(new Volume(0.9, MeasureType.cbm), (cbm - l));
            Assert.AreEqual(new Volume(-900, MeasureType.cbm), (l - cbm));
        }
    }
}
