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
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }
        Connection cls = new Connection();
        String cnstr = String.Empty;
        String qry = String.Empty;
        String qry1 = String.Empty;
        String qry2 = String.Empty;
        SqlConnection cnn;
        SqlCommand cmd;


        private void DashBoard_Load(object sender, EventArgs e)
        {
            cnstr = cls.cnstr;

            qry = "select Count(*) from CarTbl";
            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry,cnn);
            SqlDataAdapter da = new SqlDataAdapter(qry,cnn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            Carslbl.Text = dt.Rows[0][0].ToString();


            qry1= "select Count(*) from CustomerTbl";
            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry1, cnn);
            SqlDataAdapter da1 = new SqlDataAdapter(qry1, cnn);
            DataTable dt1 = new DataTable();
            da1.Fill(dt1);
            Custlbl.Text = dt1.Rows[0][0].ToString();


            qry2 = "select Count(*) from UserTbl";
            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry2, cnn);
            SqlDataAdapter da2 = new SqlDataAdapter(qry2, cnn);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            Userlbl.Text = dt2.Rows[0][0].ToString();

            
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm main = new MainForm();
            main.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
