using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MagazineOnline
{
    public partial class Home : Form
    {

        public Home()
        {
            InitializeComponent();
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 1;
            button1.FlatAppearance.BorderColor = Color.Cyan;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 1;
            button2.FlatAppearance.BorderColor = Color.Pink;
            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 1;
            button3.FlatAppearance.BorderColor = Color.LightSalmon;
        }
        int poznouhome = 0;
        public int POZNOUHOME
        {
            set
            { 
                poznouhome = value;
            }
            get
            {
                return poznouhome;
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Logare f = new Logare();
            this.Hide();
            f.ShowDialog();
            f.POZNOULOGARE = poznouhome;
            this.Show();
            poznouhome = f.POZNOULOGARE;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            HomePage f = new HomePage();
            this.Hide();
            f.ShowDialog();
            f.POZNOU = poznouhome;
            this.Show();
            poznouhome = f.POZNOU;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 f = new Form4();
            this.Hide();
            f.ShowDialog();
            f.POZNOUCREARE = poznouhome;
            this.Show();
            poznouhome=f.POZNOUCREARE;
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            label2.Visible = true;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            label2.Visible = false;
        }

        private void button3_MouseHover(object sender, EventArgs e)
        {
            label3.Visible = true;
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            label3.Visible= false;
        }

        private void button2_MouseHover(object sender, EventArgs e)
        {
            label4.Visible = true;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            label4.Visible= false;
        }

        private void panel4_Click(object sender, EventArgs e)
        {
            Logare f = new Logare();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void panel6_Click(object sender, EventArgs e)
        {
            Form4 f = new Form4();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void panel8_Click(object sender, EventArgs e)
        {
            HomePage f = new HomePage();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void panel4_MouseHover(object sender, EventArgs e)
        {
            label2.Visible = true;
        }

        private void panel4_MouseLeave(object sender, EventArgs e)
        {
            label2.Visible = false;
        }

        private void panel6_MouseHover(object sender, EventArgs e)
        {
            label3.Visible = true;
        }

        private void panel6_MouseLeave(object sender, EventArgs e)
        {
            label3.Visible = false;
        }

        private void panel8_MouseHover(object sender, EventArgs e)
        {
            label4.Visible = true;
        }

        private void panel8_MouseLeave(object sender, EventArgs e)
        {
            label4.Visible = false;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
