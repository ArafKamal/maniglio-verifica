using System.CodeDom;
using static System.Resources.ResXFileRef;

namespace KAMAL_VERIFICA_FORM
{
    internal class temperatura
    {
        // valore principale
        private float _celsius;

        // properties
        public float celsius
        {
            get { return _celsius; }
            set { _celsius = value; }
        }

        public temperatura()
        {
            _celsius = 0f;
        }

        public temperatura(float c)
        {
            // controllo zero abs
            if (c >= -273.15f)
            {
                _celsius = c;
            } else
            {
                throw new ArgumentException("Errore, valore minore di 0");
            }
        }

        public temperatura(float valore, char unit)
        {
            if (unit == 'F')
            {
                // controllo 0' abs
                if (valore >= 0)
                {
                    _celsius = (valore - 32) * 5 / 9;
                }
                else
                {
                    throw new ArgumentException("Errore, valore minore di 0");
                }
            }
            else if (unit == 'K')
            {
                // constrollo 0 abs
                if (valore >= 0)
                {
                    _celsius = valore - 273.15f;
                }
                else
                {
                    throw new ArgumentException("Errore, valore minore di 0");
                }
            }
            else
            {
                _celsius = valore;
            }
        }

        // sommma

        public static temperatura operator +(temperatura t1, temperatura t2)
        {
            return new temperatura(t1.celsius + t2.celsius);
        }

        // -
        public static temperatura operator -(temperatura t1, temperatura t2)
        {
            if ((t1.celsius - t2.celsius) >= -273.15f)
            {
                return new temperatura(t1.celsius - t2.celsius);
            } else
            {
                throw new ArgumentException("Errore, valore minore di 0");
            }
        }

        // controllo =
        public static bool operator ==(temperatura t1, temperatura t2)
        {
            return t1.celsius == t2.celsius;
        }

        // !=
        public static bool operator !=(temperatura t1, temperatura t2)
        {
            return t1.celsius != t2.celsius;
        }

        // mag e min
        public static bool operator >(temperatura t1, temperatura t2)
        {
            return t1.celsius > t2.celsius;
        }

        public static bool operator <(temperatura t1, temperatura t2)
        {
            return t1.celsius < t2.celsius;
        }

        // tostring per stampare / label
        public override string ToString()
        {
            return _celsius + " °C";
        }

        //bottone convereti affianco al display grande temperatura
        public float ConvertToFahrenheit(float c)
        {
            // controllo errore
            if (c >= -273.15)
            {
                return c * 9.0f / 5.0f + 32.0f;
            }
            else
            {
                throw new ArgumentException("Errore, valore minore di 0");
            }
        }
    }
}
