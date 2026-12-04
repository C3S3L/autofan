using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace autofan
{
    public partial class Form1 : Form
    {
        int pinAnterior = -1;
        int pinActual = 1 ;

        public Form1()
        {
            InitializeComponent();
        }

        private void A9_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void ApagarAnterior()
        {
            if (pinAnterior == 2) { E2.Visible = false; A2.Visible = true; }
            if (pinAnterior == 3) { E3.Visible = false; A3.Visible = true; }
            if (pinAnterior == 4) { E4.Visible = false; A4.Visible = true; }
            if (pinAnterior == 5) { E5.Visible = false; A5.Visible = true; }
            if (pinAnterior == 6) { E6.Visible = false; A6.Visible = true; }
            if (pinAnterior == 7) { E7.Visible = false; A7.Visible = true; }
            if (pinAnterior == 8) { E8.Visible = false; A8.Visible = true; }
            if (pinAnterior == 9) { E9.Visible = false; A9.Visible = true; }
        }

        private void ActualizarLed(int numeroPin)
        {
            if (numeroPin > 9)
            {
                numeroPin = 2;
            }
            else if (numeroPin < 2)
            {
                numeroPin = 9;
            }

            pinActual = numeroPin;
            string led = pinActual.ToString();
            label1.Text = led;

            if (serialPort1.IsOpen)
            {
                serialPort1.Write(led);
            }

            if (led == "2")
            {
                ApagarAnterior();
                E2.Visible = true;
                A2.Visible = false;
                pinAnterior = 2;
            }
            if (led == "3")
            {
                ApagarAnterior();
                E3.Visible = true;
                A3.Visible = false;
                pinAnterior = 3;
            }
            if (led == "4")
            {
                ApagarAnterior();
                E4.Visible = true;
                A4.Visible = false;
                pinAnterior = 4;
            }
            if (led == "5")
            {
                ApagarAnterior();
                E5.Visible = true;
                A5.Visible = false;
                pinAnterior = 5;
            }
            if (led == "6")
            {
                ApagarAnterior();
                E6.Visible = true;
                A6.Visible = false;
                pinAnterior = 6;
            }
            if (led == "7")
            {
                ApagarAnterior();
                E7.Visible = true;
                A7.Visible = false;
                pinAnterior = 7;
            }
            if (led == "8")
            {
                ApagarAnterior();
                E8.Visible = true;
                A8.Visible = false;
                pinAnterior = 8;
            }
            if (led == "9")
            {
                ApagarAnterior();
                E9.Visible = true;
                A9.Visible = false;
                pinAnterior = 9;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!serialPort1.IsOpen)
            {
                serialPort1.Open();
            }
            pinActual = 1;
            timer1.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            if (serialPort1.IsOpen)
            {
                serialPort1.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int destino = (pinActual < 2 || pinActual > 9) ? 9 : pinActual - 1;
            ActualizarLed(destino);
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            int destino = (pinActual < 2 || pinActual > 9) ? 2 : pinActual + 1;
            ActualizarLed(destino);
        }
    }
}
