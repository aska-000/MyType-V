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
    }
}
