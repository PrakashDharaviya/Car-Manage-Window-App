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
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
        }
        Connection cls = new Connection();
        String cnstr = String.Empty;
        String qry = String.Empty;
        SqlConnection cnn;
        SqlCommand cmd;

        private void Dispaly()
        {
            string qry = "select * from CustomerTbl";
            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry, cnn);
            cnn.Open();
            cmd.ExecuteNonQuery();
            SqlDataAdapter da = new SqlDataAdapter(qry, cnn);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            DataSet ds = new DataSet();
            da.Fill(ds);
            CustDGV.DataSource = ds.Tables[0];
            cnn.Close();
        }


        private void fillState()
        {
            string Col_Value = "StateId";
            string Col_Display = "StateName";

            // Build the SQL query
            qry = "SELECT StateId ,StateName FROM StateTbl WHERE StateId >= 0";

            StateCMB.DataSource = null;
            StateCMB.ValueMember = Col_Value;
            StateCMB.DisplayMember = Col_Display;


            DataTable dt = new DataTable();
            dt.Columns.Add(Col_Value);
            dt.Columns.Add(Col_Display);

            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry, cnn);
            cnn.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    DataRow row = dt.NewRow();
                    row[Col_Value] = rdr[Col_Value].ToString();
                    row[Col_Display] = rdr[Col_Display].ToString();
                    dt.Rows.Add(row);
                }
            }

            StateCMB.DataSource = dt;
            cnn.Close();
        }

        private void fillCity()
        {
            string Col_Value = "CityId";
            string Col_Display = "CityName";

            // Build the SQL query
            qry = "SELECT CityId ,CityName FROM CityTbl WHERE CityId >= 0";
            if (CityCMB.SelectedIndex >= 0)
            {
                qry += " AND StateId = " + StateCMB.SelectedValue + "";
            }
            CityCMB.DataSource = null;
            CityCMB.ValueMember = Col_Value;
            CityCMB.DisplayMember = Col_Display;


            DataTable dt = new DataTable();
            dt.Columns.Add(Col_Value);
            dt.Columns.Add(Col_Display);


            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry, cnn);
            cnn.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    DataRow row = dt.NewRow();
                    row[Col_Value] = rdr[Col_Value].ToString();
                    row[Col_Display] = rdr[Col_Display].ToString();
                    dt.Rows.Add(row);
                }
            }

            CityCMB.DataSource = dt;
            cnn.Close();
        }


        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm main = new MainForm();
            main.Show();
        }

        private void Cadd_Click(object sender, EventArgs e)
        {
            if (Nametxt.Text == "" || Addtxt.Text == "" || Phonetxt.Text == "")
            {
                MessageBox.Show("Missing Information..!");
            }
            else
            {
                try
                {
                    qry = "insert into CustomerTbl (CustName,CustAdd,Phone,State,City,Pincode,LicenseNo) ";
                    qry += "values('" + Nametxt.Text + "','" + Addtxt.Text + "','" + Phonetxt.Text + "',";
                    qry += "'" + StateCMB.Text.ToString() + "','" + CityCMB.Text.ToString() + "','" + Pincodetxt.Text + "','" + Licensetxt.Text + "')";
                    cnn = new SqlConnection(cnstr);
                    cmd = new SqlCommand(qry, cnn);
                    cnn.Open();
                    // string qry = "insert into UserTbl values("+Uid.Text+",'"+Uname.Text+"','"+Upass.Text+"')";
                    //SqlCommand cmd = new SqlCommand(qry, cnn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Successfully Added..!");
                    cnn.Close();

                    Dispaly();

                    Idtxt.Clear();
                    Nametxt.Clear();
                    Addtxt.Clear();
                    Phonetxt.Clear();
                    Pincodetxt.Clear();
                    Licensetxt.Clear();
                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                    MessageBox.Show(" Enter New ID..!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Idtxt.Clear();
                    Nametxt.Clear();
                    Addtxt.Clear();
                    Phonetxt.Clear();
                    Pincodetxt.Clear();
                    Licensetxt.Clear();
                }
            }

        }

        private void Customers_Load(object sender, EventArgs e)
        {
            cnstr = cls.cnstr;
            fillState();
            fillCity();
            Dispaly();
        }

        private void Cdelete_Click(object sender, EventArgs e)
        {
            if (Idtxt.Text == "")
            {
                MessageBox.Show("Missing Information...!");
            }
            else
            {
                try
                {
                    qry = "delete from CustomerTbl where CustId='" + Idtxt.Text + "'";
                    cnn = new SqlConnection(cnstr);
                    cmd = new SqlCommand(qry, cnn);
                    cnn.Open();
                    //string qry = "delete from UserTbl where Id=" + Uid.Text + ";";
                    //SqlCommand cmd = new SqlCommand(qry, cnn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Deleted Successfully...!");
                    cnn.Close();
                    Dispaly();
                    Idtxt.Clear();
                    Nametxt.Clear();
                    Addtxt.Clear();
                    Phonetxt.Clear();
                    Pincodetxt.Clear();
                    Licensetxt.Clear();
                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                }
            }
        }

        private void CustDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {

                DataGridViewRow row = this.CustDGV.Rows[e.RowIndex];

                Idtxt.Text = row.Cells[0].Value.ToString();
                Nametxt.Text = row.Cells[1].Value.ToString();
                Addtxt.Text = row.Cells[2].Value.ToString();
                Phonetxt.Text = row.Cells[3].Value.ToString();
                StateCMB.SelectedItem = row.Cells[4].Value.ToString();
                CityCMB.SelectedItem = row.Cells[5].Value.ToString();
                Pincodetxt.Text = row.Cells[6].Value.ToString();
                Licensetxt.Text = row.Cells[7].Value.ToString();
            }
        }

        private void Cedit_Click(object sender, EventArgs e)
        {
            if (Idtxt.Text == "" || Nametxt.Text == "" || Addtxt.Text == "" || Phonetxt.Text == "")
            {
                MessageBox.Show("Missing Information..!");
            }
            else
            {
                try
                {
                    qry = "update CustomerTbl set CustName='" + Nametxt.Text + "',CustAdd='" + Addtxt.Text + "',";
                    qry += "Phone='" + Phonetxt.Text + "',State='" + StateCMB.Text.ToString() + "',";
                    qry += "City='" + CityCMB.Text.ToString() + "',Pincode='" + Pincodetxt.Text + "',LicenseNo='" + Licensetxt.Text + "' where CustId= '" + Idtxt.Text + "' ";
                    cnn = new SqlConnection(cnstr);
                    cmd = new SqlCommand(qry, cnn);
                    cnn.Open();
                    // string qry = "update UserTbl set Uname='" + Uname.Text + "',Upass='" + Upass.Text + "' where Id=" + Uid.Text + " ";
                    // SqlCommand cmd = new SqlCommand(qry, cnn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Successfully Update..!");
                    cnn.Close();

                    Dispaly();

                    Idtxt.Clear();
                    Nametxt.Clear();
                    Addtxt.Clear();
                    Phonetxt.Clear();
                    Pincodetxt.Clear();
                    Licensetxt.Clear();

                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                }

            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void StateCMB_SelectedIndexChanged(object sender, EventArgs e)
        {
            fillCity();
        }
    }
}
