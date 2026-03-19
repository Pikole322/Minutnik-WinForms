using System;
using System.Windows.Forms;
using System.Drawing;
using System.ComponentModel;

namespace Minutnik
{
    public partial class Form1 : Form
    {
        private int pozosta³esekundy = 0;
        private bool timer1_Stopped = false;
        private int ButtonStartclicks = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void Start1_Click(object sender, EventArgs e)
        {
    
            if (string.IsNullOrWhiteSpace(Minutysett1.Text) || string.IsNullOrWhiteSpace(Sekundysett1.Text))
            {
                MessageBox.Show("Proszê wprowadziæ wartoœci dla minut i sekund." , "ERROR");
                return;
            }

            if (!int.TryParse(Minutysett1.Text, out int minuty) || !int.TryParse(Sekundysett1.Text, out int sekundy))
            {
                MessageBox.Show("Proszê wprowadziæ poprawne liczby dla minut i sekund.", "ERROR");
                return;
            }

            if (minuty < 0 || sekundy < 0 || sekundy >= 60)
            {
                MessageBox.Show("Proszê wprowadziæ poprawne liczby dla minut i sekund.", "ERROR");
                return;
            }

            if (timer1_Stopped == true || ButtonStartclicks != 0)
            {
                timer1_Stopped = false;
                UpdateDisplay();
                timer1.Start();
            }
            else
            {
                pozosta³esekundy = minuty * 60 + sekundy;
                UpdateDisplay();
                timer1.Start();
            }

        }

        private void Start2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Sekundysett1_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timer1_Stopped)
                return;

            if (pozosta³esekundy <= 0)
            {
                timer1.Stop();
                pozosta³esekundy = 0;
                UpdateDisplay();
                MessageBox.Show("Koniec odliczania.", "INFO");
                return;
            }

            pozosta³esekundy--;
            UpdateDisplay();

            if (pozosta³esekundy == 0)
            {
                timer1.Stop();
                MessageBox.Show("Koniec odliczania.", "INFO");
            }
        }

        private void Minutysett1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Stop1_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            timer1_Stopped = true;
            ButtonStartclicks++;
        }

        private void Reset1_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            pozosta³esekundy = 0;
            UpdateDisplay();
            Minutysett1.Text = "";
            Sekundysett1.Text = "";
        }

        private void UpdateDisplay()
        {
            int m = pozosta³esekundy / 60;
            int s = pozosta³esekundy % 60;
            TimeDisplay1.Text = $"{m:D2}:{s:D2}";
        }
    }
}
