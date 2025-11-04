using System;
using System.Windows.Forms;
using TaskManagementSystem1.Data;
using TaskManagementSystem1.Models;
using System.Linq;



namespace TaskManagementSystem1
{
    public partial class FormAdmin : Form
    {
        public FormAdmin(Istifadeci admin)
        {
            InitializeComponent();
            lblXosGeldin.Text = $"Xoş gəldin, {admin.Ad}";
        }

        private void btnIsciElaveEt_Click(object sender, EventArgs e)
        {
            string ad = txtYeniAd.Text.Trim();
            string parol = txtYeniParol.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(parol))
            {
                MessageBox.Show("Boş məlumat daxil etmək olmaz!");
                return;
            }

            if (VerilenlerBazasi.Istifadeciler.Any(x => x.Ad == ad))
            {
                MessageBox.Show("Bu adda istifadəçi artıq var!");
                return;
            }

            VerilenlerBazasi.Istifadeciler.Add(new Istifadeci
            {
                Ad = ad,
                Parol = parol,
                Rol = "isci"
            });
            VerilenlerBazasi.Saxla();

            MessageBox.Show("İşçi uğurla əlavə olundu!");
            txtYeniAd.Clear();
            txtYeniParol.Clear();
        }

        private void btnTapshiriqVer_Click(object sender, EventArgs e)
        {
            string kimedir = txtKimedir.Text.Trim();
            string basliq = txtBasliq.Text.Trim();
            string tesvir = txtTesvir.Text.Trim();

            if (!VerilenlerBazasi.Istifadeciler.Any(x => x.Ad == kimedir))
            {
                MessageBox.Show("Bu adda işçi tapılmadı!");
                return;
            }

            VerilenlerBazasi.Tapshiriqlar.Add(new Tapshiriq
            {
                Kimedir = kimedir,
                Basliq = basliq,
                Tesvir = tesvir
            });

            VerilenlerBazasi.Saxla();
            MessageBox.Show("Tapşırıq göndərildi!");
            txtKimedir.Clear();
            txtBasliq.Clear();
            txtTesvir.Clear();
        }
    }
}
