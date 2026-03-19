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

        private int elapsedSeconds2 = 0;
        private bool timer2_Running = false;

        public Form1()
        {
            InitializeComponent();
            UpdateDisplay();
            UpdateDisplay2();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
        }

        
        private void Start1_Click(object sender, EventArgs e)
        {
            if (pozosta³esekundy == 0)
            {
                if (string.IsNullOrWhiteSpace(Minutysett1.Text) || string.IsNullOrWhiteSpace(Sekundysett1.Text))
                {
                    MessageBox.Show("Proszê wprowadziæ wartoœci dla minut i sekund.", "ERROR");
                    return;
                }

                if (!int.TryParse(Minutysett1.Text, out int minuty) || !int.TryParse(Sekundysett1.Text, out int sekundy))
                {
                    MessageBox.Show("Proszê wprowadziæ poprawne liczby dla minut i sekund.", "ERROR");
                    return;
                }

                if (minuty < 0 || sekundy < 0 || sekundy >= 60)
                {
                    MessageBox.Show("Proszê wprowadziæ poprawne liczby dla minut i sekund (sekundy: 0-59).", "ERROR");
                    return;
                }

                pozosta³esekundy = minuty * 60 + sekundy;
            }
            timer1_Stopped = false;
            UpdateDisplay();
            timer1.Interval = 1000;
            timer1.Start();
        }

        private void Stop1_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            timer1_Stopped = true;
        }

        private void Reset1_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            pozosta³esekundy = 0;
            UpdateDisplay();
            Minutysett1.Text = "";
            Sekundysett1.Text = "";
            timer1_Stopped = false;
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
                timer1_Stopped = true;
                return;
            }

            pozosta³esekundy--;
            UpdateDisplay();

            if (pozosta³esekundy == 0)
            {
                timer1.Stop();
                MessageBox.Show("Koniec odliczania.", "INFO");
                timer1_Stopped = true;
            }
        }

        private void UpdateDisplay()
        {
            int m = pozosta³esekundy / 60;
            int s = pozosta³esekundy % 60;
            TimeDisplay1.Text = $"{m:D2}:{s:D2}";
        }

        private void Start2_Click(object sender, EventArgs e)
        {
            timer2_Running = true;
            timer2.Interval = 1000;
            timer2.Start();
        }

        private void Stop2_Click(object sender, EventArgs e)
        {
            timer2.Stop();
            timer2_Running = false;
        }

        private void Reset2_Click(object sender, EventArgs e)
        {
            timer2.Stop();
            timer2_Running = false;
            elapsedSeconds2 = 0;
            UpdateDisplay2();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (!timer2_Running)
                return;

            elapsedSeconds2++;
            UpdateDisplay2();
        }

        private void UpdateDisplay2()
        {
            int m = elapsedSeconds2 / 60;
            int s = elapsedSeconds2 % 60;
            TimeDisplay2.Text = $"{m:D2}:{s:D2}";
        }

        private void Sekundysett1_TextChanged(object sender, EventArgs e) { }
        private void Minutysett1_TextChanged(object sender, EventArgs e) { }
    }
}
