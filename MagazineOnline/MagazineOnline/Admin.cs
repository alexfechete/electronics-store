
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
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }
        int pozprodus, poztransport;

        private void Form7_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database1DataSet.Cont' table. You can move, or remove it, as needed.
            this.contTableAdapter.Fill(this.database1DataSet.Cont);
            // TODO: This line of code loads data into the 'database1DataSet.Delivery' table. You can move, or remove it, as needed.
            this.deliveryTableAdapter.Fill(this.database1DataSet.Delivery);
            // TODO: This line of code loads data into the 'database1DataSet.Produs' table. You can move, or remove it, as needed.
            this.produsTableAdapter.Fill(this.database1DataSet.Produs);
            FormBorderStyle = FormBorderStyle.FixedSingle;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            decimal cnt = 0;
            pozprodus = Convert.ToInt32(listBox1.SelectedValue);
            for (int i= 0; i<database1DataSet.Produs.Count; i++)
                if (pozprodus==i)
                {
                    if (textBox1.Text=="")
                    {
                        MessageBox.Show("Adaugati un pret nou pentru produs");
                    }
                    else
                    {
                        database1DataSet.Produs[i].Pret=Convert.ToInt32(textBox1.Text);
                        cnt = database1DataSet.Produs[i].Pret;
                        this.produsTableAdapter.UpdateQueryPret(cnt, pozprodus);
                        this.produsTableAdapter.Fill(this.database1DataSet.Produs);
                    }
                }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            decimal cnt = 0;
            poztransport = Convert.ToInt32(listBox3.SelectedValue);
            for (int i = 0; i < database1DataSet.Delivery.Count; i++)
                if (poztransport == i)
                {
                    if (textBox2.Text == "")
                    {
                        MessageBox.Show("Adaugati un pret nou pentru firma de transport");
                    }
                    else
                    {
                        database1DataSet.Delivery[i].Pret_Livrare = Convert.ToInt32(textBox2.Text);
                        cnt = database1DataSet.Delivery[i].Pret_Livrare;
                        this.deliveryTableAdapter.UpdateQuery(cnt, poztransport);
                        this.deliveryTableAdapter.Fill(this.database1DataSet.Delivery);
                    }
                }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            decimal cnt = 0;
            int pozcont = Convert.ToInt32(listBox7.SelectedValue);
            for (int i = 0; i < database1DataSet.Cont.Count; i++)
                if (pozcont == i)
                {
                    if (textBox3.Text == "")
                    {
                        MessageBox.Show("Adaugati un pret nou pentru firma de transport");
                    }
                    else
                    {
                        database1DataSet.Cont[i].Suma_Card = Convert.ToInt32(textBox3.Text);
                        cnt = database1DataSet.Cont[i].Suma_Card;
                        this.contTableAdapter.UpdateQuerySumaCard(cnt, pozcont);
                        this.contTableAdapter.Fill(this.database1DataSet.Cont);
                    }
                }
        }

        private void produsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.produsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database1DataSet);

        }
    }
}
