using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MagazineOnline
{
    public partial class Cosul : Form
    {
        int idcos = 0;
        public int IDCOS
        {
            set
            {
                idcos = value;
            }
            get
            {
                return idcos;
            }
        }
        int poznoucos = 0;
        public int POZNOUCOS
        {
            set 
            { 
                poznoucos = value; 
            }
            get
            {
                return poznoucos;
            }
        }
        int[] v = new int[101];
        int poz;
        int pers, cnt1, cnt2;
        decimal pretLivrare=0;
        decimal pret = 0, total = 0;
        public Cosul()
        {
            InitializeComponent();
        }

        private void cosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.cosBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database1DataSet);

        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database1DataSet.Delivery' table. You can move, or remove it, as needed.
            this.deliveryTableAdapter.Fill(this.database1DataSet.Delivery);
            // TODO: This line of code loads data into the 'database1DataSet.Produs' table. You can move, or remove it, as needed.
            this.produsTableAdapter.Fill(this.database1DataSet.Produs);
            // TODO: This line of code loads data into the 'database1DataSet.Produs' table. You can move, or remove it, as needed.
            this.produsTableAdapter.Fill(this.database1DataSet.Produs);
            // TODO: This line of code loads data into the 'database1DataSet.Cont' table. You can move, or remove it, as needed.
            this.contTableAdapter.Fill(this.database1DataSet.Cont);
            // TODO: This line of code loads data into the 'database1DataSet.Produs' table. You can move, or remove it, as needed.
            this.produsTableAdapter.Fill(this.database1DataSet.Produs);
            // TODO: This line of code loads data into the 'database1DataSet.Produs' table. You can move, or remove it, as needed.
            this.produsTableAdapter.Fill(this.database1DataSet.Produs);
            // TODO: This line of code loads data into the 'database1DataSet.Cos' table. You can move, or remove it, as needed.
            this.cosTableAdapter.Fill(this.database1DataSet.Cos);
            this.cosTableAdapter.FillByPersoanacos(this.database1DataSet.Cos, idcos);
            string cos = "", checkout = "", cantitate = "";
            for (int i=0;  i<database1DataSet.Cos.Count; i++)
            {
                int c = database1DataSet.Cos[i].Produs_Id;
                cos+=database1DataSet.Produs[c-1].Produs+"\n";
            }
            richTextBox1.Text= cos;
            for (int i=0; i<database1DataSet.Cos.Count; i++)
            {
                pret = 0;
                int c= database1DataSet.Cos[i].Produs_Id;
                for (int j = 1; j <= database1DataSet.Cos[i].Cantitate_Produs; j++)
                    pret += database1DataSet.Cos[i].Pret_Produs;
                total += pret;
                checkout += database1DataSet.Produs[c - 1].Produs + " " + Convert.ToString(pret) + "| " + "\n";
                checkout += "-----------------------------------" + "\n";
                cantitate += "(x" + database1DataSet.Cos[i].Cantitate_Produs + ")"+ "\n";
                cantitate += "\n";
            }
            richTextBox2.Text= checkout;
            richTextBox3.Text = cantitate;
            textBox1.Text = Convert.ToString(total);
            FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < database1DataSet.Cos.Count; i++)
                poznoucos++;
            // int linii = database1DataSet.Cos.Count;
            //for (int i = 0; i <= linii; i++)
            {
                this.cosTableAdapter.DeleteQueryCos();
                this.cosTableAdapter.Fill(this.database1DataSet.Cos);
            }
            this.contTableAdapter.UpdateQuery(0, idcos+1);
            this.contTableAdapter.Fill(this.database1DataSet.Cont);
            richTextBox1.Text = "";
            richTextBox2.Text = "";
            richTextBox3.Text = "";
            textBox1.Text = "";
            textBox2.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            decimal cnt = 0;
            if (textBox1.Text == "0" || textBox1.Text == "")
            {
                MessageBox.Show("Trebuie sa adaugati cel putin un produs in cos pentru a achizitiona");
            }
            else if (database1DataSet.Cont[idcos].Suma_Card < Convert.ToDecimal(textBox1.Text))
            {
                MessageBox.Show("Nu aveti fonduri suficiente");
            }
            else if (textBox2.Text == "") 
            {
                MessageBox.Show("Trebuie sa adaugati o firma de transport");
            }
            else
            {
                for (int i = 0; i < database1DataSet.Cos.Count; i++)
                    poznoucos++;
                for (int i = 0; i < database1DataSet.Cos.Count; i++)
                {
                    for (int j = 1; j <= database1DataSet.Cos[i].Cantitate_Produs; j++)
                    {
                        poz = database1DataSet.Cos[i].Produs_Id;
                        poz--;
                        database1DataSet.Produs[poz].Greutate++;
                        cnt1 = database1DataSet.Produs[poz].Greutate;
                        this.produsTableAdapter.UpdateQuery(cnt1, poz);
                    }
                }
                // int linii=database1DataSet.Cos.Count;
                // for (int i = 0; i <= linii; i++)
                {
                    this.cosTableAdapter.DeleteQueryCos();
                    this.cosTableAdapter.Fill(this.database1DataSet.Cos);
                }
                this.contTableAdapter.UpdateQuery(0, idcos + 1);
                this.contTableAdapter.Fill(this.database1DataSet.Cont);
                cnt = database1DataSet.Cont[idcos].Suma_Card;
                cnt = cnt - Convert.ToDecimal(textBox1.Text);
                this.contTableAdapter.UpdateQuerySumaCard(cnt, idcos + 1);
                this.contTableAdapter.Fill(this.database1DataSet.Cont);
                richTextBox1.Text = "";
                richTextBox2.Text = "";
                richTextBox3.Text = "";
                textBox1.Text = "";
                textBox2.Text = "";
                MessageBox.Show("Produsele au fost achizitionate cu succes");
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || textBox1.Text == "")
            {
                MessageBox.Show("Trebuie sa adaugati cel putin un produs in cos pentru a alege firma de transport");
            }

            else
            {
                if (textBox2.Text != "")
                    total -= pretLivrare;
                pretLivrare = Convert.ToDecimal(listBox1.SelectedValue);
                total += pretLivrare;
                textBox1.Text = Convert.ToString(total);
                textBox2.Text = Convert.ToString(pretLivrare);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void deliveryDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }
    }
}
