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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database1DataSet.Cont' table. You can move, or remove it, as needed.
            this.contTableAdapter.Fill(this.database1DataSet.Cont);
            button1.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string util = "", pass = "";
            bool ok = false;
            if (textBox1.Text != "")
                util = textBox1.Text;
            else
                MessageBox.Show("Scrieti nume de Utilizator!");
            if (textBox2.Text != "")
                pass = textBox2.Text;
            else
                MessageBox.Show("Completati campul Parola!");
            Form3 g = new Form3();
            for (int i = 0; i < database1DataSet.Cont.Count; i++)
            {
                if (util == database1DataSet.Cont[i].Nume &&
                    pass == database1DataSet.Cont[i].Parola)
                {
                    ok = true;
                   
                    g.IDD = i;
                    g.LOGAT = 1;
                    
                }
            }
            if (ok == true)
            {
                MessageBox.Show("Logare cu succes!");
                this.Hide();
                g.ShowDialog();

            }
            else
            {
                MessageBox.Show("Utilizatorul cautat nu exista.\n"
                   + "Verificati corectitudine datelor," +
                    "sau creati cont nou.");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 h = new Form4();
            this.Hide();
            h.ShowDialog();
        }

        private void contBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.contBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database1DataSet);

        }
    }
}
