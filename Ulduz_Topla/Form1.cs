using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ulduz_toplama
{
    public partial class Form1 : Form
    {
        Random r = new Random();
        int xal = 0;
        int vaxt = 30;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button2.Visible = false;
            label1.Text = "Xal: 0";
            label2.Text = "Vaxt: 30";
        }

        private void yeniYer()
        {
            button2.Left = r.Next(0, ClientSize.Width - button2.Width);
            button2.Top = r.Next(panel1.Height, ClientSize.Height - button2.Height);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            xal = 0;
            vaxt = 30;
            label1.Text = "Xal: 0";
            label2.Text = "Vaxt: 30";
            yeniYer();
            button2.Visible = true;
            button1.Enabled = false;
            timer1.Start();
            timer2.Start();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            yeniYer();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            xal++;
            label1.Text = "Xal: " + xal;
            yeniYer();
            timer2.Stop();
            timer2.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            vaxt--;
            label2.Text = "Vaxt: " + vaxt;
            if (vaxt <= 0)
            {
                oyunBitdi();
            }
        }

        private void oyunBitdi()
        {
            timer1.Stop();
            timer2.Stop();
            button2.Visible = false;
            button1.Enabled = true;
            MessageBox.Show("Oyun bitdi! Sizin xal: " + xal, "Nəticə", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
