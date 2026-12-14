using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace soz_oyunu
{
    public partial class Form1 : Form
    {
        string[] sozler = { "kitab", "qələm", "dəftər", "məktəb", "kompüter", "proqram", "bayraq", "vətən" };

        string secilenSoz;
        char[] gizliSoz;
        int can;
        List<char> yoxlanilanHerfler = new List<char>();
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            OyunuBaslat();
        }

        private void OyunuBaslat()
        {
            secilenSoz = sozler[rnd.Next(sozler.Length)].ToLower();

            gizliSoz = new char[secilenSoz.Length];
            for (int i = 0; i < secilenSoz.Length; i++)
            {
                gizliSoz[i] = '_';
            }

            can = 3;
            yoxlanilanHerfler.Clear();

            EkraniYenile();
            txtHerf.Clear();
            txtHerf.Focus();
        }

        private void EkraniYenile()
        {
            lblSoz.Text = string.Join(" ", gizliSoz);
            lblCan.Text = "Qalan can: " + can;
        }

        private void btnYoxla_Click(object sender, EventArgs e)
        {
            string daxilEdilen = txtHerf.Text.Trim().ToLower();
            txtHerf.Clear();
            txtHerf.Focus();

            if (string.IsNullOrEmpty(daxilEdilen) || !char.IsLetter(daxilEdilen[0]))
            {
                MessageBox.Show("Zəhmət olmasa bir hərf daxil edin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            char herf = daxilEdilen[0];

            if (yoxlanilanHerfler.Contains(herf))
            {
                MessageBox.Show("Bu hərfi artıq yoxlamısınız!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            yoxlanilanHerfler.Add(herf);
            bool tapildi = false;

            for (int i = 0; i < secilenSoz.Length; i++)
            {
                if (secilenSoz[i] == herf)
                {
                    gizliSoz[i] = herf;
                    tapildi = true;
                }
            }

            if (!tapildi)
            {
                can--;
            }

            EkraniYenile();

            if (!new string(gizliSoz).Contains("_"))
            {
                MessageBox.Show($"Təbriklər! Sözü tapdınız: {secilenSoz.ToUpper()}", "Qazandınız!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OyunuBaslat();
            }
            else if (can <= 0)
            {
                MessageBox.Show($"Təəssüf, uduzdunuz! Doğru söz: {secilenSoz.ToUpper()}", "Oyun bitdi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                OyunuBaslat();
            }
        }
    }
}