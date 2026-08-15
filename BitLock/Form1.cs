using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BitLock
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lbl_status.Text = "";
        }

  

        private async void button2_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "" || lblPath.Text =="")
            {
                button2.Enabled = true;
                lbl_status.Text = "Sai ồi cục vàng ơi!";
                lbl_status.ForeColor = Color.Red;
                return;
            }
            FolderBrowserDialog dlg = new FolderBrowserDialog();

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblPath.Text = dlg.SelectedPath;
                button2.Enabled = false;
                lbl_status.Text = "Đang lock cục vàng ơi.....";
                lbl_status.ForeColor = Color.Red;


                await Task.Run(() =>
                    {
                        CryptoHelper.LockFolder(lblPath.Text, txtPassword.Text);
                    });

                lbl_status.ForeColor = Color.Green;
                lbl_status.Text = "Xong rồi nhe cục vàng ơi!";
                button2.Enabled = true;
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {


            if (txtPassword.Text == "" || lblPath.Text == "")
            {
                button2.Enabled = true;
                lbl_status.Text = "Mk không nhập vậy cục vàng ơi!";
                lbl_status.ForeColor = Color.Red;
                return;
            }


            OpenFileDialog dlg =new OpenFileDialog();

            dlg.Filter = "Lock File|*.lock";

            if (dlg.ShowDialog()
                == DialogResult.OK)
            {
                button3.Enabled = false;
                lbl_status.Text = "Đang mở ra nhe cục vàng ơi.....";
                lbl_status.ForeColor = Color.Red;
                try
                {
                    await Task.Run(() =>
                    {
                        CryptoHelper.UnlockFolder(
                            dlg.FileName,
                            txtPassword.Text);
                    });

                   // MessageBox.Show("Mở khóa thành công!");
                }
              
                catch (Exception ex)
                {
                    MessageBox.Show(
                          "Sai mật khẩu!",
                          "Thông báo",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Warning);

                    lbl_status.ForeColor = Color.Red;
                    lbl_status.Text = "Xong phim!";
                    button3.Enabled = true;
                    return;

                }

                lbl_status.ForeColor = Color.Green;
                lbl_status.Text = "Mở rồi đó cục vàng ơi!";
                button3.Enabled = true;
                txtPassword.Text = "";
            }
        }
    }
}
