using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    public enum MeasureType { cbm, ml, l, bbl };

    public class Volume
    {
        private double value;
        private MeasureType type;

        public Volume(double value, MeasureType type)
        {
            this.value = value;
            this.type = type;
        }

        public string Verbose()
        {
            string typeVerbose = "";
            switch (this.type)
            {
                case MeasureType.cbm:
                    typeVerbose = "куб.м.";
                    break;
                case MeasureType.ml:
                    typeVerbose = "мл.";
                    break;
                case MeasureType.l:
                    typeVerbose = "л.";
                    break;
                case MeasureType.bbl:
                    typeVerbose = "барр.";
                    break;
            }
            return String.Format("{0} {1}", this.value, typeVerbose);
        }

        //сложение
        public static Volume operator +(Volume instance, double number)
        {
            var newValue = instance.value + number;
           
            var volume = new Volume(newValue, instance.type);
            
            return volume;
        }

        
        public static Volume operator +(double number, Volume instance)
        { 
            return instance + number;
        }

        // умножение
        public static Volume operator *(Volume instance, double number)
        {
            return new Volume(instance.value * number, instance.type);
        }

        public static Volume operator *(double number, Volume instance)
        {
            return instance * number;
        }

        // вычитание
        public static Volume operator -(Volume instance, double number)
        {
            return new Volume(instance.value - number, instance.type);
        }

        public static Volume operator -(double number, Volume instance)
        {
            return instance - number;
        }

        // деление
        public static Volume operator /(Volume instance, double number)
        {
            return new Volume(instance.value / number, instance.type);
        }

        public static Volume operator /(double number, Volume instance)
        {
            return instance / number;
        }

        public Volume To(MeasureType newType)
        {
            var newValue = this.value;

            
            if (this.type == MeasureType.cbm)
            {
                switch (newType)
                {
                    case MeasureType.cbm:
                        newValue = this.value;
                        break;
                    case MeasureType.ml:
                        newValue = this.value * 1000000;
                        break;
                    case MeasureType.l:
                        newValue = this.value * 1000;
                        break;
                    case MeasureType.bbl:
                        newValue = this.value / 0.158987;
                        break;
                }
            }
            
            else if (newType == MeasureType.cbm)
            {
                switch (this.type)
                {
                    case MeasureType.cbm:
                        newValue = this.value;
                        break;
                    case MeasureType.ml:
                        newValue = this.value / 1000000;
                        break;
                    case MeasureType.l:
                        newValue = this.value / 1000;
                        break;
                    case MeasureType.bbl:
                        newValue = this.value * 0.158987;
                        break;
                }
            }
            
            else
            {
                newValue = this.To(MeasureType.cbm).To(newType).value;
            }

            return new Volume(newValue, newType);
        }
 
        public static Volume operator +(Volume instance1, Volume instance2)
        {
            return instance1 + instance2.To(instance1.type).value;
        }

        public static Volume operator -(Volume instance1, Volume instance2)
        {
            return instance1 - instance2.To(instance1.type).value;
        }

        public static bool operator >(Volume a, Volume b)
        {
            return a.To(MeasureType.cbm).value > b.To(MeasureType.cbm).value;
        }

        public static bool operator <(Volume a, Volume b)
        {
            return a.To(MeasureType.cbm).value < b.To(MeasureType.cbm).value;
        }

        public static bool operator ==(Volume a, Volume b)
        {
            return a.To(MeasureType.cbm).value == b.To(MeasureType.cbm).value;
        }

        public static bool operator !=(Volume a, Volume b)
        {
            return a.To(MeasureType.cbm).value != b.To(MeasureType.cbm).value;

        }

        public override bool Equals(object obj)
        {
            if (obj is Volume)
            {
                return this == obj as Volume;
            }
            return false;
        }

    }
}
