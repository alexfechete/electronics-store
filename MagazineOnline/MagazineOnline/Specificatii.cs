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
    public partial class Specificatii : Form
    {
        int i_prod = 0;
        public int I_PROD
        {
            set 
            { 
                i_prod = value; 
            }
            get 
            { 
                return i_prod; 
            }
        }
        int poz = 0;
        public int POZ
        {
            set
            {
                poz = value;
            }
            get
            {
                return poz;
            }
        }
        int iddd = 0;
        public int IDDD
        {
            set { iddd = value; }
            get { return iddd; }
        }
        int log = 0;
        public int LOG
        {
            set
            {
                log = value;
            }
            get
            {
                return log;
            }
        }

        string fisimag = "";
        public string IMAGINE
        {
            set
            {
                fisimag = value;
            }
        }
        string prodnum = "";
        public string NUME
        {
            set
            {
                prodnum = value;
            }
        }
        string prodpret = "";
        public string PRET
        {
            set
            {
                prodpret = value;
            }
        }
        string descriere = "";
        public string DESCRIERE
        {
            set
            {
                descriere = value;
            }
        }
        int poznouspec = 0;
        public int POZNOUSPEC
        {
            set
            {
                poznouspec= value;
            }
            get
            { 
                return poznouspec; 
            }
        }
        public Specificatii()
        {
            InitializeComponent();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (log == 0)
                MessageBox.Show("Pentru a adauga in cos sau achizitiona un produs trebuie sa va logati intr-un cont!");
            else
            {
                int j, ok = 0, cnt1, cnt2;
                for (j = 0; j < database1DataSet.Cos.Count && ok == 0; j++)
                    if (database1DataSet.Cos[j].Persoana_Id == iddd && database1DataSet.Cos[j].Produs_Id == i_prod)
                    {
                        database1DataSet.Cont[iddd].cantitate_cos++;
                        cnt1 = database1DataSet.Cont[iddd].cantitate_cos;
                        database1DataSet.Cos[j].Cantitate_Produs++;
                        cnt2 = database1DataSet.Cos[j].Cantitate_Produs;
                        button10.Visible = true;
                        button10.Text = database1DataSet.Cont[iddd].cantitate_cos.ToString();
                        ok = 1;
                        this.cosTableAdapter.UpdateQuery(cnt2, j + 1 + poznouspec);
                        this.cosTableAdapter.Fill(this.database1DataSet.Cos);
                        this.contTableAdapter.UpdateQuery(cnt1, iddd + 1);
                        this.contTableAdapter.Fill(this.database1DataSet.Cont);

                    }
                if (ok == 0)
                {
                    database1DataSet.Cont[iddd].cantitate_cos++;
                    cnt1 = database1DataSet.Cont[iddd].cantitate_cos;
                    this.contTableAdapter.UpdateQuery(cnt1, iddd + 1);
                    this.contTableAdapter.Fill(this.database1DataSet.Cont);
                    this.cosTableAdapter.InsertQuery(iddd, i_prod, 1, database1DataSet.Produs[poz].Pret);
                    this.cosTableAdapter.Fill(this.database1DataSet.Cos);
                    button10.Visible = true;
                    button10.Text = database1DataSet.Cont[iddd].cantitate_cos.ToString();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database1DataSet.Delivery' table. You can move, or remove it, as needed.
            this.deliveryTableAdapter.Fill(this.database1DataSet.Delivery);
            // TODO: This line of code loads data into the 'database1DataSet.Produs' table. You can move, or remove it, as needed.
            this.produsTableAdapter.Fill(this.database1DataSet.Produs);
            // TODO: This line of code loads data into the 'database1DataSet.Cos' table. You can move, or remove it, as needed.
            this.cosTableAdapter.Fill(this.database1DataSet.Cos);
            // TODO: This line of code loads data into the 'database1DataSet.Cont' table. You can move, or remove it, as needed.
            this.contTableAdapter.Fill(this.database1DataSet.Cont);
            pictureBox1.Image = Image.FromFile(fisimag);
            label2.Text = prodnum;
            label3.Text = prodpret;
            richTextBox1.LoadFile(descriere);
            button10.Visible = false;
            if (database1DataSet.Cont[iddd].cantitate_cos > 0)
            {
                button10.Visible = true;
                button10.Text = database1DataSet.Cont[iddd].cantitate_cos.ToString();
            }
            else
            {
                button10.Visible = false;
            }
            FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void contBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.contBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database1DataSet);

        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (log==1)
            {
                Cosul g = new Cosul();
                g.IDCOS = iddd;
                g.POZNOUCOS = poznouspec;
                this.Hide();
                g.ShowDialog();
                poznouspec = g.POZNOUCOS;
                this.Show();
            }
            else
            {
                MessageBox.Show("Pentru a vedea cosul trebuie sa va logati intr-un cont!");
            }
        }
    }
}
