using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MagazineOnline
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        int poznoucreare = 0;
        public int POZNOUCREARE
        {
            set 
            { 
                poznoucreare = value;
            }
            get
            {
                return poznoucreare;
            }
        }

        private void contBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.contBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database1DataSet);

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database1DataSet.Cont' table. You can move, or remove it, as needed.
            this.contTableAdapter.Fill(this.database1DataSet.Cont);
            button1.Enabled = false;
            FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string util = "", pass1 = "", pass2 = "";
            bool ok1 = false, ok2 = false;
            if (textBox1.Text != "")
                util = textBox1.Text;
            else
                MessageBox.Show("Scrieti nume de Utilizator!");
            if (textBox2.Text != "")
            {
                pass1 = textBox2.Text;
                ok1 = true;
            }
            else
                MessageBox.Show("Completati campul Parola!");
            if (textBox3.Text != "")
            {
                pass2 = textBox3.Text;
                ok2 = true;
            }
            else
                MessageBox.Show("Completati campul Confirmare parola!");
            if (ok1 == true && ok2 == true && pass1 == pass2)
            {
                contTableAdapter.InsertQuery(util, pass1, 0);
                this.contTableAdapter.Fill(this.database1DataSet.Cont);
                MessageBox.Show("Cont creat cu succes!");
                Logare f = new Logare();
                this.Hide();
                f.POZNOULOGARE = poznoucreare;
                f.ShowDialog();
            }
            else
                MessageBox.Show("Parola din cele doua campuri nu corespund!");
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = true;
        }
        int ok = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            if (ok == 0)
            {
                textBox2.PasswordChar = '*';
                textBox3.PasswordChar = '*';
                button2.Text = "Reveal";
                ok = 1;
                panel3.Visible = false;
                panel4.Visible = true;
            }
            else
            {
                textBox2.PasswordChar = '\0';
                textBox3.PasswordChar = '\0';
                button2.Text = "Hide";
                ok = 0;
                panel4.Visible = false;
                panel3.Visible = true;
            }
        }
    }
}
