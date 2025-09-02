using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenCV_Image_Compression__Arithmetic_Coding
{

    public class ArithmeticCoder
    {
        // Häufigkeitstabelle für jedes Byte (Symbol)
        private readonly Dictionary<byte, int> _freqs;
        // Gesamtanzahl aller Symbole
        private readonly int _total;


        public ArithmeticCoder(Dictionary<byte, int> freqs)
        {
            _freqs = freqs;
            _total = freqs.Values.Sum();
        }

        public double Encode(List<byte> data)
        {
            double low = 0.0;
            double high = 1.0;

            // Für jedes Symbol im Datenstrom
            foreach (byte symbol in data)
            {
                double range = high - low;
                double cumProb = 0.0;

                // Durchlaufe alle Symbole in aufsteigender Reihenfolge
                foreach (var kv in _freqs.OrderBy(frequency => frequency.Key))
                {
                    double prob = (double)kv.Value / _total;
                    if (kv.Key == symbol)
                    {
                        // Passe das Intervall für das aktuelle Symbol an
                        high = low + range * (cumProb + prob);
                        low = low + range * cumProb;
                        break;
                    }
                    cumProb += prob;
                }
            }
            // Rückgabe des Mittelpunkts des Endintervalls
            return (low + high) / 2.0;
        }
    }
}
