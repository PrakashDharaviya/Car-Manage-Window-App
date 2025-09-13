using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Data.SqlClient;

namespace CarRental
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        Connection cls = new Connection();
        String cnstr = String.Empty;
        String qry = String.Empty;
        SqlConnection cnn;
        SqlCommand cmd;


        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Unametxt.Text = "";
            Upasstxt.Text = "";
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            qry = "select * from UserTbl where Uname = '"+ Unametxt.Text +"' and Upass = '"+ Upasstxt.Text +"'";
            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry, cnn);
            cnn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
           
            if (dr.Read() == true)
            {
                this.Hide();
                MainForm main = new MainForm();
                main.Show();                
            }
            else
            {
                MessageBox.Show("Wrong UserName Or Password","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            cnn.Close();
            Unametxt.Clear();
            Upasstxt.Clear();

        }

        private void Login_Load(object sender, EventArgs e)
        {
            cnstr = cls.cnstr;
        }

        private void ShowPassChk_CheckedChanged(object sender, EventArgs e)
        {
            if (ShowPassChk.Checked)
            {
                Upasstxt.PasswordChar = '\0';
            }
            else
            {
                Upasstxt.PasswordChar = '•';
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignUp sign = new SignUp();
            sign.Show();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
