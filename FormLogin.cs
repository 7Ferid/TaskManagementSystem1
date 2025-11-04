using System;
using System.Linq;
using System.Windows.Forms;
using TaskManagementSystem1.Data;
using TaskManagementSystem1.Models;

namespace TaskManagementSystem1
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            VerilenlerBazasi.Yukle();
        }

        private void btnDaxilOl_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string parol = txtParol.Text.Trim();

            var istifadeci = VerilenlerBazasi.Istifadeciler
                .FirstOrDefault(x => x.Ad == ad && x.Parol == parol);

            if (istifadeci == null)
            {
                MessageBox.Show("Belə istifadəçi yoxdur və ya parol yanlışdır!");
                return;
            }

            if (istifadeci.Rol == "admin")
            {
                FormAdmin f = new FormAdmin(istifadeci);
                f.Show();
            }
            else
            {
                FormEmployee f = new FormEmployee(istifadeci);
                f.Show();
            }

            this.Hide();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}

