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
    public partial class Form3 : Form
    {
        int logat = 0;
        public int LOGAT
        {
            set
            {
                logat = value;
            }
            get
            {
                return logat;
            }
        }
        int idd = 0;
        public int IDD
        {
            set
            {
                idd = value;
            }
            get
            {
                return idd;
            }
        }

        int i = 0, cnt = 0, id_produs=1;
        int[] v = new int[100];
        string fisierimagine = "";
        public Form3()
        {
            InitializeComponent();
        }

        private void contBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.contBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database1DataSet);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (i > 0)
            {
                i--;
                label1.Text = database1DataSet.Produs[i].Produs;
                label5.Text = Convert.ToString(database1DataSet.Produs[i].Pret) + "Lei";
                Image poza = Image.FromFile(@"Imagini\" + database1DataSet.Produs[i].File_Imagine);
                id_produs = database1DataSet.Produs[i].Id;
                pictureBox1.Image = poza;
                button2.Enabled = true;
            }
            if (i == 0)
            {
                button1.Enabled = false;
                button2.Enabled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (i + 2 == database1DataSet.Produs.Count)
            {
                button2.Enabled = false;
            }
            if (i + 1 < database1DataSet.Produs.Count)
            {
                i++;
                label1.Text = database1DataSet.Produs[i].Produs;
                label5.Text = Convert.ToString(database1DataSet.Produs[i].Pret) + "Lei";
                Image poza = Image.FromFile(@"Imagini\" + database1DataSet.Produs[i].File_Imagine);
                id_produs = database1DataSet.Produs[i].Id;
                pictureBox1.Image = poza;
                button1.Enabled = true;

            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string descrier = @"Descrieri\" + label1.Text + ".rtf";
            fisierimagine = @"Imagini\" + database1DataSet.Produs[i].File_Imagine.ToString();
            Form5 f = new Form5();
            if (logat == 1)
                f.LOG = 1;
            else
                f.LOG = 0;
            f.IDDD = idd;
            f.POZ = i;
            f.I_PROD = id_produs;
            f.IMAGINE = fisierimagine;
            f.NUME = label1.Text;
            f.PRET = label5.Text;
            f.DESCRIERE = descrier;
            this.Hide();
            f.ShowDialog();
            this.contTableAdapter.Fill(this.database1DataSet.Cont);
            this.cosTableAdapter.Fill(this.database1DataSet.Cos);
            if (database1DataSet.Cont[idd].cantitate_cos>0)
            {
                button10.Visible = true;
                button10.Text = database1DataSet.Cont[idd].cantitate_cos.ToString();
            }
            this.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            
            if (logat == 0)
                MessageBox.Show("Pentru a adauga in cos sau achizitiona un produs trebuie sa va logati intr-un cont!");
            else
            {
                int j, ok = 0, cnt1, cnt2;
                for (j = 0; j < database1DataSet.Cos.Count && ok == 0; j++)
                    if (database1DataSet.Cos[j].Persoana_Id == idd && database1DataSet.Cos[j].Produs_Id == id_produs)
                    {
                        database1DataSet.Cont[idd].cantitate_cos++;
                        cnt1 = database1DataSet.Cont[idd].cantitate_cos;
                        database1DataSet.Cos[j].Cantitate_Produs++;
                        cnt2 = database1DataSet.Cos[j].Cantitate_Produs;
                        button10.Visible = true;
                        button10.Text = database1DataSet.Cont[idd].cantitate_cos.ToString();
                        ok = 1;
                        this.cosTableAdapter.UpdateQuery(cnt2,j+1);
                        this.cosTableAdapter.Fill(this.database1DataSet.Cos);
                        this.contTableAdapter.UpdateQuery(cnt1, idd+1);
                        this.contTableAdapter.Fill(this.database1DataSet.Cont);

                    }
                if (ok == 0)
                {
                    database1DataSet.Cont[idd].cantitate_cos++;
                    cnt1 = database1DataSet.Cont[idd].cantitate_cos;
                    this.contTableAdapter.UpdateQuery(cnt1, idd+1);
                    this.contTableAdapter.Fill(this.database1DataSet.Cont);
                    this.cosTableAdapter.InsertQuery(idd, id_produs, 1, database1DataSet.Produs[i].Pret);
                    this.cosTableAdapter.Fill(this.database1DataSet.Cos);
                    button10.Visible = true;
                    button10.Text = database1DataSet.Cont[idd].cantitate_cos.ToString();
                }
            }
        }

        private void telefoaneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.produsTableAdapter.FillByTelefoane(this.database1DataSet.Produs);
            i = 0;
            label1.Text = database1DataSet.Produs[i].Produs;
            label5.Text = Convert.ToString(database1DataSet.Produs[i].Pret) + "Lei";
            Image poza = Image.FromFile(@"Imagini\" + database1DataSet.Produs[i].File_Imagine);
            pictureBox1.Image = poza;
            button1.Enabled = false;
            button2.Enabled = true;
            groupBox2.Visible = true;
            groupBox3.Visible = false;
        }

        private void calculatoareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.produsTableAdapter.FillByCalculatoare(this.database1DataSet.Produs);
            i = 0;
            label1.Text = database1DataSet.Produs[i].Produs;
            label5.Text = Convert.ToString(database1DataSet.Produs[i].Pret) + "Lei";
            Image poza = Image.FromFile(@"Imagini\" + database1DataSet.Produs[i].File_Imagine);
            pictureBox1.Image = poza;
            button1.Enabled = false;
            button2.Enabled = true;
            groupBox3.Visible = true;
            groupBox2.Visible = false;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            button6.Text = "Cont";
            button6.Enabled = true;
            button6.BackColor = Color.Red;
            button9.Enabled = false;
            button9.Visible = false;
            logat = 0;
            button10.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form2 g = new Form2();
            this.Hide();
            g.ShowDialog();
            if (logat == 1)
            {
                button6.Text = "Logat";
                button6.Enabled = false;
                button6.BackColor = Color.Green;
                button9.Enabled = true;
                button9.Visible = true;
                cnt = database1DataSet.Cont[idd].cantitate_cos;
                if (database1DataSet.Cont[idd].cantitate_cos > 0)
                {
                    button10.Visible = true;
                    button10.Text = database1DataSet.Cont[idd].cantitate_cos.ToString();
                }
                else
                {
                    button10.Visible = false;
                }
            }
            else
            {
                button6.Text = "Cont";
                button6.Enabled = true;
                button6.BackColor = Color.Red;
                button9.Enabled = false;
                button9.Visible = false;
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if ((checkBox1.Checked == true && checkBox2.Checked == true) || (checkBox1.Checked == false && checkBox2.Checked == false))
            {
                this.produsTableAdapter.FillByTelefoane(this.database1DataSet.Produs);
                i = 0;
                label1.Text = database1DataSet.Produs[i].Produs;
                label5.Text = Convert.ToString(database1DataSet.Produs[i].Pret) + "Lei";
                Image poza = Image.FromFile(@"Imagini\" + database1DataSet.Produs[i].File_Imagine);
                pictureBox1.Image = poza;
                button1.Enabled = false;
                button2.Enabled = true;
            }
            else if (checkBox1.Checked == true)
            {
                this.produsTableAdapter.FillByIphone(this.database1DataSet.Produs);
                i = 0;
                label1.Text = database1DataSet.Produs[i].Produs;
                label5.Text = Convert.ToString(database1DataSet.Produs[i].Pret) + "Lei";
                Image poza = Image.FromFile(@"Imagini\" + database1DataSet.Produs[i].File_Imagine);
                pictureBox1.Image = poza;
                button1.Enabled = false;
                button2.Enabled = true;
            }
            else
            {
                this.produsTableAdapter.FillBySamsung(this.database1DataSet.Produs);
                i = 0;
                label1.Text = database1DataSet.Produs[i].Produs;
                label5.Text = Convert.ToString(database1DataSet.Produs[i].Pret) + "Lei";
                Image poza = Image.FromFile(@"Imagini\" + database1DataSet.Produs[i].File_Imagine);
                pictureBox1.Image = poza;
                button1.Enabled = false;
                button2.Enabled = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if ((checkBox3.Checked == true && checkBox4.Checked == true) || (checkBox3.Checked == false && checkBox4.Checked == false))
            {
                this.produsTableAdapter.FillByCalculatoare(this.database1DataSet.Produs);
                i = 0;
                label1.Text = database1DataSet.Produs[i].Produs;
                label5.Text = Convert.ToString(database1DataSet.Produs[i].Pret) + "Lei";
                Image poza = Image.FromFile(@"Imagini\" + database1DataSet.Produs[i].File_Imagine);
                pictureBox1.Image = poza;
                button1.Enabled = false;
                button2.Enabled = true;
            }
            else if (checkBox3.Checked == true)
            {
                this.produsTableAdapter.FillByLaptop(this.database1DataSet.Produs);
                i = 0;
                label1.Text = database1DataSet.Produs[i].Produs;
                label5.Text = Convert.ToString(database1DataSet.Produs[i].Pret) + "Lei";
                Image poza = Image.FromFile(@"Imagini\" + database1DataSet.Produs[i].File_Imagine);
                pictureBox1.Image = poza;
                button1.Enabled = false;
                button2.Enabled = true;
            }
            else
            {
                this.produsTableAdapter.FillByDesktop(this.database1DataSet.Produs);
                i = 0;
                label1.Text = database1DataSet.Produs[i].Produs;
                label5.Text = Convert.ToString(database1DataSet.Produs[i].Pret) + "Lei";
                Image poza = Image.FromFile(@"Imagini\" + database1DataSet.Produs[i].File_Imagine);
                pictureBox1.Image = poza;
                button1.Enabled = false;
                button2.Enabled = true;
            }
        }

        private void meniuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (logat==1)
            {
                Form6 g = new Form6();
                this.Hide();
                g.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Pentru a vedea cosul trebuie sa va logati intr-un cont!");
            }

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database1DataSet.Cos' table. You can move, or remove it, as needed.
            this.cosTableAdapter.Fill(this.database1DataSet.Cos);
            // TODO: This line of code loads data into the 'database1DataSet.Produs' table. You can move, or remove it, as needed.
            this.produsTableAdapter.Fill(this.database1DataSet.Produs);
            // TODO: This line of code loads data into the 'database1DataSet.Cos' table. You can move, or remove it, as needed.
            this.cosTableAdapter.Fill(this.database1DataSet.Cos);
            // TODO: This line of code loads data into the 'database1DataSet.Cont' table. You can move, or remove it, as needed.
            this.contTableAdapter.Fill(this.database1DataSet.Cont);
            label1.Text = database1DataSet.Produs[i].Produs;
            label5.Text = Convert.ToString(database1DataSet.Produs[i].Pret) + "Lei";
            Image poza = Image.FromFile(@"Imagini\" + database1DataSet.Produs[i].File_Imagine);
            pictureBox1.Image = poza;
            button1.Enabled = false;
            if (logat == 1)
            {
                button6.Text = "Logat";
                button6.Enabled = false;
                button6.BackColor = Color.Green;
                button9.Enabled = true;
                button9.Visible = true;
            }
            else
            {
                button6.Text = "Cont";
                button6.Enabled = true;
                button6.BackColor = Color.Red;
                button9.Enabled = false;
                button9.Visible = false;
            }
            button10.Visible = false;
            if (database1DataSet.Cont[idd].cantitate_cos > 0)
            {
                button10.Visible = true;
                button10.Text = database1DataSet.Cont[idd].cantitate_cos.ToString();
            }
            else
            {
                button10.Visible = false;
            }

        }
    }
}
