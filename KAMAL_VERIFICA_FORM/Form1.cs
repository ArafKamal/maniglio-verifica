using System.Diagnostics.Eventing.Reader;

namespace KAMAL_VERIFICA_FORM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // variabile globale che è il valore della label temperaturacorrente
        temperatura tutto = new temperatura(0.00f);

        // boh, se elimino queste 3 esplode tutto
        private void label2_Click(object sender, EventArgs e)
        {

        }

        // bottone Ceslisupofs
        private void buttonc_Click(object sender, EventArgs e)
        {
            // controllo se vuoto
            if (valore.Text.Length > 0)
            {
                temperatura temp = new temperatura(float.Parse(valore.Text));
                temperaturacorrente.Text = temp.ToString();
                tutto = temp;
            }
            else
            {
                temperatura temp = new temperatura(0.0f);
                temperaturacorrente.Text = temp.ToString();
                tutto = temp;
            }
        }

        // bottone kelvin
        private void buttonk_Click(object sender, EventArgs e)
        {
            // controllo se vuoto
            if (valore.Text.Length > 0)
            {
                temperatura temp = new temperatura(float.Parse(valore.Text), 'K');
                temperaturacorrente.Text = temp.celsius.ToString() + " ° K";
                tutto = new temperatura(float.Parse(valore.Text));
            }
            else
            {
                temperatura temp = new temperatura(0, 'K');
                temperaturacorrente.Text = temp.celsius.ToString() + " ° K";
                tutto = new temperatura(0.0f);
            }
        }

        // bottone farh..

        private void buttonf_Click(object sender, EventArgs e)
        {
            // controllo se vuoto
            if (valore.Text.Length > 0)
            {
                temperatura temp = new temperatura(float.Parse(valore.Text), 'F');
                temperaturacorrente.Text = temp.celsius.ToString() + " ° F";


            }
            else
            {
                temperatura temp = new temperatura(0, 'F');
                temperaturacorrente.Text = temp.celsius.ToString() + " ° F";
                tutto = new temperatura(0.0f);
            }
        }

        // somma
        private void somma_Click(object sender, EventArgs e)
        {
            temperatura temp1 = new temperatura(tutto.celsius);
            temperatura temp2 = new temperatura(float.Parse(operando.Text));
            temperaturacorrente.Text = (temp1 + temp2).ToString();
            tutto = (temp1 + temp2);
        }

        // minore
        private void minore_Click(object sender, EventArgs e)
        {
            temperatura temp1 = new temperatura(tutto.celsius);
            temperatura temp2 = new temperatura(float.Parse(operando.Text));
            temperaturacorrente.Text = (temp2 < temp1).ToString();
        }

        // ,maggiore
        private void maggiore_Click(object sender, EventArgs e)
        {
            temperatura temp1 = new temperatura(tutto.celsius);
            temperatura temp2 = new temperatura(float.Parse(operando.Text));
            temperaturacorrente.Text = (temp2 > temp1).ToString();
        }

        // differenza
        private void differenza_Click(object sender, EventArgs e)
        {
            temperatura temp1 = new temperatura(tutto.celsius);
            temperatura temp2 = new temperatura(float.Parse(operando.Text));
            temperaturacorrente.Text = (temp1 - temp2).ToString();
            tutto = (temp1 - temp2);
        }

        // bottone conversione
        private void convertiinf_Click(object sender, EventArgs e)
        {
            temperatura temp1 = new temperatura(tutto.celsius);
            temperaturacorrente.Text = temp1.ConvertToFahrenheit(temp1.celsius).ToString() + " °F";
        }
    }
}
