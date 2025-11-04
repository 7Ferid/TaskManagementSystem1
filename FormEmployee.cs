using System;
using System.Windows.Forms;
using TaskManagementSystem1.Data;
using TaskManagementSystem1.Models;
using System.Linq;

namespace TaskManagementSystem1
{
    public partial class FormEmployee : Form
    {
        private Istifadeci _isci;

        public FormEmployee(Istifadeci isci)
        {
            InitializeComponent();
            _isci = isci;
            lblAd.Text = $"Salam, {_isci.Ad}";
            TapshiriqlariYukle();
        }

        private void TapshiriqlariYukle()
        {
            lstTapshiriqlar.Items.Clear();
            var tapshiriqlar = VerilenlerBazasi.Tapshiriqlar
                .Where(t => t.Kimedir == _isci.Ad);

            foreach (var t in tapshiriqlar)
                lstTapshiriqlar.Items.Add($"{t.Basliq}: {t.Tesvir}");
        }

        private void btnNeticeYaz_Click(object sender, EventArgs e)
        {
            if (lstTapshiriqlar.SelectedIndex == -1)
            {
                MessageBox.Show("Tapşırıq seçin!");
                return;
            }

            string secilmis = lstTapshiriqlar.SelectedItem.ToString();
            string netice = txtNetice.Text.Trim();

            var tap = VerilenlerBazasi.Tapshiriqlar
                .FirstOrDefault(t => secilmis.Contains(t.Basliq));

            if (tap != null)
            {
                tap.Netice = netice;
                VerilenlerBazasi.Saxla();
                MessageBox.Show("Nəticə göndərildi!");
            }
        }
    }
}
