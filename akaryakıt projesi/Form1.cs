using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace akaryakıt_projesi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double D_BENZİN95 = 0, D_BENZİN97 = 0, D_DİZEL = 0, D_EURODİZEL = 0, D_LPG = 0;
        double F_BENZİN95 = 0, F_BENZİN97 = 0, F_DİZEL = 0, F_EURODİZEL = 0, F_LPG = 0;
        double E_BENZİN95 = 0, E_BENZİN97 = 0, E_DİZEL = 0, E_EURODİZEL = 0, E_LPG = 0;

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        double S_BENZİN95 = 0, S_BENZİN97 = 0, S_DİZEL = 0, S_EURODİZEL = 0, S_LPG = 0;

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            S_BENZİN95 = double.Parse(numericUpDown1.Value.ToString());
            S_BENZİN97 = double.Parse(numericUpDown2.Value.ToString());
            S_DİZEL = double.Parse(numericUpDown3.Value.ToString());
            S_EURODİZEL = double.Parse(numericUpDown4.Value.ToString());
            S_LPG = double.Parse(numericUpDown5.Value.ToString());
            if(numericUpDown1.Enabled==true)
            {
                D_BENZİN95 = D_BENZİN95 - S_BENZİN95;
                label39.Text = Convert.ToString(S_BENZİN95 * F_BENZİN95);
            }
            else if(numericUpDown2.Enabled==true)
            {
                D_BENZİN97 = D_BENZİN97 - S_BENZİN95;
                label39.Text = Convert.ToString(S_BENZİN97 * F_BENZİN97);
            }
            else if (numericUpDown3.Enabled == true)
            {
                D_DİZEL = D_DİZEL - S_DİZEL;
                label39.Text = Convert.ToString(S_DİZEL * F_DİZEL);
            }
            else if (numericUpDown4.Enabled == true)
            {
                D_EURODİZEL = D_EURODİZEL - S_EURODİZEL;
                label39.Text = Convert.ToString(S_EURODİZEL * F_EURODİZEL);
            }
            else if (numericUpDown5.Enabled == true)
            {
                D_LPG = D_LPG - S_LPG;
                label39.Text = Convert.ToString(S_LPG * F_LPG);
            }
            DEPO_BİLGİLERİ[0] = Convert.ToString(D_BENZİN95);
            DEPO_BİLGİLERİ[1] = Convert.ToString(D_BENZİN97);
            DEPO_BİLGİLERİ[2] = Convert.ToString(D_DİZEL);
            DEPO_BİLGİLERİ[3] = Convert.ToString(D_EURODİZEL);
            DEPO_BİLGİLERİ[4] = Convert.ToString(D_LPG);
            System.IO.File.WriteAllLines(Application.StartupPath + "//DEPO1.TXT",DEPO_BİLGİLERİ);
            TXT_DEPO_OKU();
            TXT_DEPO_YAZ();
            PROGESSBAR_GÜNCELLE();
            numaricupdown_value();

            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            numericUpDown3.Value = 0;
            numericUpDown4.Value = 0;
            numericUpDown5.Value = 0;


        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBox1.Text=="BENZİN 95")
            {
                numericUpDown1.Enabled = true;
                numericUpDown2.Enabled = false;
                numericUpDown3.Enabled = false;
                numericUpDown4.Enabled = false;
                numericUpDown5.Enabled = false;
            }
            else if(comboBox1.Text=="BENZİN 97")
            {
                numericUpDown1.Enabled = false;
                numericUpDown2.Enabled = true;
                numericUpDown3.Enabled = false;
                numericUpDown4.Enabled = false;
                numericUpDown5.Enabled = false;
            }
            else if (comboBox1.Text == "DİZEL")
            {
                numericUpDown1.Enabled = false;
                numericUpDown2.Enabled = false;
                numericUpDown3.Enabled = true;
                numericUpDown4.Enabled = false;
                numericUpDown5.Enabled = false;
            }
            else if (comboBox1.Text == "EURO DİZEL")
            {
                numericUpDown1.Enabled = false;
                numericUpDown2.Enabled = false;
                numericUpDown3.Enabled = false;
                numericUpDown4.Enabled = true;
                numericUpDown5.Enabled = false;
            }
            else if (comboBox1.Text == "LPG")
            {
                numericUpDown1.Enabled = false;
                numericUpDown2.Enabled = false;
                numericUpDown3.Enabled = false;
                numericUpDown4.Enabled = false;
                numericUpDown5.Enabled = true;
            }
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            numericUpDown3.Value = 0;
            numericUpDown4.Value = 0;
            numericUpDown5.Value = 0;
            label39.Text = "_______";




        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                F_BENZİN95 = F_BENZİN95 + (F_BENZİN95 * Convert.ToDouble(textBox6.Text) / 100);
                FİYAT_BİLGİLERİ[0] = Convert.ToString(F_BENZİN95);
            }
            catch
            {
                textBox6.Text = "HATA";
            }
            try
            {
                F_BENZİN97 = F_BENZİN97 + (F_BENZİN97 * Convert.ToDouble(textBox7.Text) / 100);
                FİYAT_BİLGİLERİ[1] = Convert.ToString(F_BENZİN97);
            }
            catch
            {
                textBox7.Text = "HATA";
            }
            try
            {
                F_DİZEL = F_DİZEL + (F_DİZEL* Convert.ToDouble(textBox8.Text) / 100);
                FİYAT_BİLGİLERİ[2] = Convert.ToString(F_DİZEL);
            }
            catch
            {
                textBox8.Text = "HATA";
            }
            try
            {
                F_EURODİZEL = F_EURODİZEL + (F_EURODİZEL * Convert.ToDouble(textBox9.Text) / 100);
                FİYAT_BİLGİLERİ[3] = Convert.ToString(F_EURODİZEL);
            }
            catch
            {
                textBox9.Text = "HATA";
            }
            try
            {
                F_LPG = F_LPG + (F_LPG * Convert.ToDouble(textBox10.Text) / 100);
                FİYAT_BİLGİLERİ[4] = Convert.ToString(F_LPG);
            }
            catch
            {
                textBox10.Text = "HATA";
            }
            System.IO.File.WriteAllLines(Application.StartupPath + "//FİYAT.txt", FİYAT_BİLGİLERİ);
            TXT_FİYAT_OKU();
            TXT_FİYAT_YAZ();

        }

        String[] DEPO_BİLGİLERİ;
        String[] FİYAT_BİLGİLERİ;

       /* private void TXT_DEPO_OKU()
         {
             DEPO_BİLGİLERİ = System.IO.File.ReadAllLines(Application.StartupPath + "\\DEPO.TXT");
             D_BENZİN95 = Convert.ToDouble(DEPO_BİLGİLERİ[0]);
             D_BENZİN97 = Convert.ToDouble(DEPO_BİLGİLERİ[1]);
             D_DİZEL = Convert.ToDouble(DEPO_BİLGİLERİ[2]);
             D_EURODİZEL = Convert.ToDouble(DEPO_BİLGİLERİ[3]);
             D_LPG = Convert.ToDouble(DEPO_BİLGİLERİ[4]);
         }*/
        private void button1_Click(object sender, EventArgs e)
        {
            TXT_DEPO_OKU();
            try
            {
                E_BENZİN95 = Convert.ToDouble(textBox1.Text);
                if (1000 < E_BENZİN95 + D_BENZİN95 || E_BENZİN95 < 0)
                {
                    textBox1.Text = "HATA";
                }
                else
                    DEPO_BİLGİLERİ[0] = Convert.ToString(D_BENZİN95 + E_BENZİN95);

            }
            catch
            {


                textBox1.Text = "HATA";
            }
            try
            {
                E_BENZİN97 = Convert.ToDouble(textBox5.Text);
                if (1000 < E_BENZİN97 + D_BENZİN97 || E_BENZİN97 < 0)
                {
                    textBox5.Text = "HATA";
                }
                else
                    DEPO_BİLGİLERİ[1] = Convert.ToString(D_BENZİN97 + E_BENZİN97);

            }
            catch
            {


                textBox5.Text = "HATA";
            }
            try
            {
                E_DİZEL = Convert.ToDouble(textBox4.Text);
                if (1000 < E_DİZEL + D_DİZEL || E_DİZEL < 0)
                {
                    textBox4.Text = "HATA";
                }
                else
                    DEPO_BİLGİLERİ[2] = Convert.ToString(D_DİZEL + E_DİZEL);

            }
            catch
            {


                textBox4.Text = "HATA";
            }
            try
            {
                E_EURODİZEL = Convert.ToDouble(textBox2.Text);
                if (1000 < E_EURODİZEL + D_EURODİZEL || E_EURODİZEL < 0)
                {
                    textBox2.Text = "HATA";
                }
                else
                    DEPO_BİLGİLERİ[3] = Convert.ToString(D_EURODİZEL + E_EURODİZEL);

            }
            catch
            {


                textBox2.Text = "HATA";
            }
            try
            {
                E_LPG = Convert.ToDouble(textBox3.Text);
                if (1000 < E_LPG + D_LPG || E_LPG < 0)
                {
                    textBox3.Text = "HATA";
                }
                else
                    DEPO_BİLGİLERİ[4] = Convert.ToString(D_LPG + E_LPG);

            }
            catch
            {


                textBox3.Text = "HATA";
            }
            System.IO.File.WriteAllLines(Application.StartupPath + "//DEPO1.txt", DEPO_BİLGİLERİ);
            TXT_DEPO_OKU();
            TXT_DEPO_YAZ();
            PROGESSBAR_GÜNCELLE();
            numaricupdown_value();
        }
        private void TXT_DEPO_OKU()
        {
            DEPO_BİLGİLERİ = System.IO.File.ReadAllLines(Application.StartupPath + "\\DEPO1.txt");

            // Satırları tek tek göster
            

            if (DEPO_BİLGİLERİ.Length >= 2)
            {
                D_BENZİN95 = Convert.ToDouble(DEPO_BİLGİLERİ[0]);
                D_BENZİN97 = Convert.ToDouble(DEPO_BİLGİLERİ[1]);
                D_DİZEL = Convert.ToDouble(DEPO_BİLGİLERİ[2]);
                D_EURODİZEL = Convert.ToDouble(DEPO_BİLGİLERİ[3]);
                D_LPG = Convert.ToDouble(DEPO_BİLGİLERİ[4]);
            }
            else
            {
                MessageBox.Show("DEPO.txt dosyasında yeterli veri yok!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TXT_DEPO_YAZ()
        {
            label8.Text = D_BENZİN95.ToString("N");
            label7.Text = D_BENZİN97.ToString("N");
            label2.Text = D_DİZEL.ToString("N");
            label9.Text = D_EURODİZEL.ToString("N");
            label10.Text = D_LPG.ToString("N");

        }

        private void TXT_FİYAT_OKU()
        {
            FİYAT_BİLGİLERİ = System.IO.File.ReadAllLines(Application.StartupPath + "//FİYAT.TXT");
            F_BENZİN95 = Convert.ToDouble(FİYAT_BİLGİLERİ[0]);
            F_BENZİN97 = Convert.ToDouble(FİYAT_BİLGİLERİ[1]);
            F_DİZEL = Convert.ToDouble(FİYAT_BİLGİLERİ[2]);
            F_EURODİZEL = Convert.ToDouble(FİYAT_BİLGİLERİ[3]);
            F_LPG = Convert.ToDouble(FİYAT_BİLGİLERİ[4]);

        }
        private void TXT_FİYAT_YAZ()
        {
            label17.Text = F_BENZİN95.ToString("N");
            label18.Text = F_BENZİN97.ToString("N");
            label19.Text = F_DİZEL.ToString("N");
            label20.Text = F_EURODİZEL.ToString("N");
            label21.Text = F_LPG.ToString("N");
            
        }
        private void PROGESSBAR_GÜNCELLE()
        {
            progressBar1.Value = Convert.ToInt16(D_BENZİN95);
            progressBar5.Value = Convert.ToInt16(D_BENZİN97);
            progressBar4.Value = Convert.ToInt16(D_DİZEL);
            progressBar3.Value = Convert.ToInt16(D_EURODİZEL);
            progressBar2.Value = Convert.ToInt16(D_LPG);

        }
        private void numaricupdown_value()
        {
            numericUpDown1.Maximum = decimal.Parse(D_BENZİN95.ToString());
            numericUpDown2.Maximum = decimal.Parse(D_BENZİN97.ToString());
            numericUpDown3.Maximum = decimal.Parse(D_DİZEL.ToString());
            numericUpDown4.Maximum = decimal.Parse(D_EURODİZEL.ToString());
            numericUpDown5.Maximum = decimal.Parse(D_LPG.ToString());

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "AKARYAKIT OTOMASYONU";
            progressBar1.Maximum = 1000;
            progressBar2.Maximum = 1000;
            progressBar3.Maximum = 1000;
            progressBar4.Maximum = 1000;
            progressBar5.Maximum = 1000;

            TXT_DEPO_OKU();
            TXT_DEPO_YAZ();
            TXT_FİYAT_OKU();
            TXT_FİYAT_YAZ();
            PROGESSBAR_GÜNCELLE();
            numaricupdown_value();
            string[] yakit_türleri = { "BENZİN 97", "BENZİN 95", "DİZEL", "EURO DİZEL", "LPG"};
            comboBox1.Items.AddRange(yakit_türleri);

           numericUpDown1.Enabled = false;
            numericUpDown2.Enabled = false;
            numericUpDown3.Enabled = false;
            numericUpDown4.Enabled = false;
            numericUpDown5.Enabled = false;

            numericUpDown1.DecimalPlaces = 2;
            numericUpDown2.DecimalPlaces = 2;
            numericUpDown3.DecimalPlaces = 2;
            numericUpDown4.DecimalPlaces = 2;
            numericUpDown5.DecimalPlaces = 2;

            numericUpDown1.Increment = 0.1M;
            numericUpDown2.Increment = 0.1M;
            numericUpDown3.Increment = 0.1M;
            numericUpDown4.Increment = 0.1M;
            numericUpDown5.Increment = 0.1M;

            numericUpDown1.ReadOnly = true;
            numericUpDown2.ReadOnly = true;
            numericUpDown3.ReadOnly = true;
            numericUpDown4.ReadOnly = true;
            numericUpDown5.ReadOnly = true;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }
    }
}
