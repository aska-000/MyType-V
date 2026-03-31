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
            Assert.AreEqual("5,25 л.", volume.Verbose());
        }

        [Test]
        public void SubNumberTest()
        {
            var volume = new Volume(3, MeasureType.l);
            volume = volume - 1.75;
            Assert.AreEqual("1,25 л.", volume.Verbose());
        }

        [Test]
        public void MulByNumberTest()
        {
            var volume = new Volume(3, MeasureType.l);
            volume = volume * 3;
            Assert.AreEqual("9 л.", volume.Verbose());
        }

        [Test]
        public void DivByNumberTest()
        {
            var volume = new Volume(3, MeasureType.l);
            volume = volume / 3;
            Assert.AreEqual("1 л.", volume.Verbose());
        }

        [Test]
        public void CbmToAnyTest()
        {
            Volume volume;

            volume = new Volume(1, MeasureType.cbm);
            Assert.AreEqual("1000 л.", volume.To(MeasureType.l).Verbose());

            volume = new Volume(1, MeasureType.cbm);
            Assert.AreEqual("1000000 мл.", volume.To(MeasureType.ml).Verbose());

            volume = new Volume(1, MeasureType.cbm);
            Assert.AreEqual("6,289822438312567 барр.", volume.To(MeasureType.bbl).Verbose());
        }

        [Test]
        public void AnyToCbmTest()
        {
            Volume volume;

            volume = new Volume(1000, MeasureType.l);
            Assert.AreEqual("1 куб.м.", volume.To(MeasureType.cbm).Verbose());

            volume = new Volume(1000000, MeasureType.ml);
            Assert.AreEqual("1 куб.м.", volume.To(MeasureType.cbm).Verbose());

            volume = new Volume(1, MeasureType.bbl);
            Assert.AreEqual("0,158987 куб.м.", volume.To(MeasureType.cbm).Verbose());
        }

        [Test]
        public void AddSubDifferentTypesTest()
        {
            var l = new Volume(100, MeasureType.l);
            var cbm = new Volume(1, MeasureType.cbm);

            Assert.AreEqual("1100 л.", (l + cbm).Verbose());
            Assert.AreEqual("1,1 куб.м.", (cbm + l).Verbose());

            Assert.AreEqual("0,9 куб.м.", (cbm - l).Verbose());
            Assert.AreEqual("-900 л.", (l - cbm).Verbose());
        }

        [Test]
        public void EqualsTest()
        {
            
            var volume1 = new Volume(1, MeasureType.l);
            var volume2 = new Volume(1000, MeasureType.ml);

            Assert.IsTrue(volume1.Equals(volume2));
        }
    }
}
