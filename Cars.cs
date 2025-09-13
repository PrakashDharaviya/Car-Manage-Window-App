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
    public partial class Cars : Form
    {
        public Cars()
        {
            InitializeComponent();
        }
        Connection cls = new Connection();
        String cnstr = String.Empty;
        String qry = String.Empty;
        SqlConnection cnn;
        SqlCommand cmd;

       
        private void fillBrand()
        {
            string Col_Value = "BrandId";
            string Col_Display = "BrandName";

            // Build the SQL query
            qry = "SELECT BrandId ,BrandName FROM BrandTbl WHERE BrandId >= 0";

            BrandCMB.DataSource = null;
            BrandCMB.DisplayMember = Col_Display;
            BrandCMB.ValueMember = Col_Value;


            DataTable dt = new DataTable();
            dt.Columns.Add(Col_Display);
            dt.Columns.Add(Col_Value);

            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry, cnn);
            cnn.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    DataRow row = dt.NewRow();
                    row[Col_Display] = rdr[Col_Display].ToString();
                    row[Col_Value] = rdr[Col_Value].ToString();
                    dt.Rows.Add(row);
                }
            }

            BrandCMB.DataSource = dt;

        }

        private void fillModel()
        {
            string Col_Value = "ModelId";
            string Col_Display = "ModelName";

            // Build the SQL query
            qry = "SELECT ModelId ,ModelName FROM ModelTbl WHERE ModelId >= 0";
            if (BrandCMB.SelectedIndex >= 0)
            {
                qry += " AND BrandId = " + BrandCMB.SelectedValue + "";
            }
            ModelCMB.DataSource = null;
            ModelCMB.DisplayMember = Col_Display;
            ModelCMB.ValueMember = Col_Value;


            DataTable dt = new DataTable();
            dt.Columns.Add(Col_Display);
            dt.Columns.Add(Col_Value);


            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry, cnn);
            cnn.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    DataRow row = dt.NewRow();
                    row[Col_Display] = rdr[Col_Display].ToString();
                    row[Col_Value] = rdr[Col_Value].ToString();
                    dt.Rows.Add(row);
                }
            }

            ModelCMB.DataSource = dt;

        }
        private void fillColor()
        {
            string Col_Value = "ColorId";
            string Col_Display = "ColorName";

            // Build the SQL query
            qry = "SELECT ColorId ,ColorName FROM ColorTbl WHERE ColorId >= 0";

            ColorCMB.DataSource = null;
            ColorCMB.DisplayMember = Col_Display;
            ColorCMB.ValueMember = Col_Value;


            DataTable dt = new DataTable();
            dt.Columns.Add(Col_Display);
            dt.Columns.Add(Col_Value);

            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry, cnn);
            cnn.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    DataRow row = dt.NewRow();
                    row[Col_Display] = rdr[Col_Display].ToString();
                    row[Col_Value] = rdr[Col_Value].ToString();
                    dt.Rows.Add(row);
                }
            }

            ColorCMB.DataSource = dt;

        }

        private void fillFuel()
        {
            string Col_Value = "FuelId";
            string Col_Display = "FuelName";

            // Build the SQL query
            qry = "SELECT FuelId ,FuelName FROM FuelTbl WHERE FuelId >= 0";

            FuelCMB.DataSource = null;
            FuelCMB.DisplayMember = Col_Display;
            FuelCMB.ValueMember = Col_Value;


            DataTable dt = new DataTable();
            dt.Columns.Add(Col_Display);
            dt.Columns.Add(Col_Value);

            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry, cnn);
            cnn.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    DataRow row = dt.NewRow();
                    row[Col_Display] = rdr[Col_Display].ToString();
                    row[Col_Value] = rdr[Col_Value].ToString();
                    dt.Rows.Add(row);
                }
            }

            FuelCMB.DataSource = dt;

        }

        private void fillPermit()
        {
            string Col_Value = "PermitId";
            string Col_Display = "PermitName";

            // Build the SQL query
            qry = "SELECT PermitId ,PermitName FROM PermitTbl WHERE PermitId >= 0";

            PermitCMB.DataSource = null;
            PermitCMB.DisplayMember = Col_Display;
            PermitCMB.ValueMember = Col_Value;


            DataTable dt = new DataTable();
            dt.Columns.Add(Col_Display);
            dt.Columns.Add(Col_Value);

            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry, cnn);
            cnn.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    DataRow row = dt.NewRow();
                    row[Col_Display] = rdr[Col_Display].ToString();
                    row[Col_Value] = rdr[Col_Value].ToString();
                    dt.Rows.Add(row);
                }
            }

            PermitCMB.DataSource = dt;

        }

        private void Dispaly()
        {
            string qry = "select * from CarTbl";
            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry, cnn);
            cnn.Open();
            cmd.ExecuteNonQuery();
            SqlDataAdapter da = new SqlDataAdapter(qry, cnn);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            DataSet ds = new DataSet();
            da.Fill(ds);
            CarDGV.DataSource = ds.Tables[0];
            cnn.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void Cadd_Click(object sender, EventArgs e)
        {

            if (Regtxt.Text == "" || Pricetxt.Text == "" || Passtxt.Text == "" || AirBagtxt.Text == "")
            {
                MessageBox.Show("Missing Information..!");
            }
            else
            {
                try
                {
                    qry = "insert into CarTbl ";
                    qry += "(RegNum,Brand,Model,Price,Status,Color,NoOfPassenger,FuelType,Permit,NoOfAirBags,Date) ";
                    qry += "values('" + Regtxt.Text + "','" + BrandCMB.Text.ToString() + "','" + ModelCMB.Text.ToString() + "',";
                    qry += "" + Pricetxt.Text + ",'" + StatusCMB.SelectedItem.ToString() + "','" + ColorCMB.SelectedItem.ToString() + "',";
                    qry += "" + Passtxt.Text + ",'" + FuelCMB.SelectedItem.ToString() + "','" + PermitCMB.SelectedItem.ToString() + "',";
                    qry += "" + AirBagtxt.Text + ",'" + Date.Text + "')";
                    cnn = new SqlConnection(cnstr);
                    cmd = new SqlCommand(qry, cnn);
                    cnn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cars Successfully Added..!");
                    cnn.Close();

                    Dispaly();

                    Regtxt.Clear();
                    Pricetxt.Clear();
                    Passtxt.Clear();
                    AirBagtxt.Clear();
                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                    // MessageBox.Show("Data Is Same , Enter New Data..!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    Regtxt.Clear();
                    Pricetxt.Clear();
                    Passtxt.Clear();
                    AirBagtxt.Clear();

                }
            }
        }


        private void Cars_Load(object sender, EventArgs e)
        {
            cnstr = cls.cnstr;
            fillBrand();
            fillModel();
            fillColor();
            fillFuel();
            fillPermit();
            Dispaly();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Cdelete_Click(object sender, EventArgs e)
        {
            if (CarIdtxt.Text == "")
            {
                MessageBox.Show("Missing Information...!");
            }
            else
            {
                try
                {
                    qry = "delete from CarTbl where CarId= " + CarIdtxt.Text + "";
                    cnn = new SqlConnection(cnstr);
                    cmd = new SqlCommand(qry, cnn);

                    cnn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Car Deleted Successfully...!");
                    cnn.Close();

                    Dispaly();

                    Regtxt.Clear();
                    Pricetxt.Clear();
                    Passtxt.Clear();
                    AirBagtxt.Clear();

                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                }
            }
        }

        private void CarDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {

                DataGridViewRow row = this.CarDGV.Rows[e.RowIndex];

                CarIdtxt.Text = row.Cells[0].Value.ToString();
                Regtxt.Text = row.Cells[1].Value.ToString();
                BrandCMB.Text = row.Cells[2].Value.ToString();
                ModelCMB.Text = row.Cells[3].Value.ToString();
                StatusCMB.SelectedItem = row.Cells[4].Value.ToString();
                Pricetxt.Text = row.Cells[5].Value.ToString();
                ColorCMB.SelectedItem = row.Cells[6].Value.ToString();
                Passtxt.Text = row.Cells[7].Value.ToString();
                FuelCMB.SelectedItem = row.Cells[8].Value.ToString();
                PermitCMB.SelectedItem = row.Cells[9].Value.ToString();
                AirBagtxt.Text = row.Cells[10].Value.ToString();
            }
        }

        private void Cedit_Click(object sender, EventArgs e)
        {
            if (Regtxt.Text == "" || Pricetxt.Text == "" || Passtxt.Text == "" || AirBagtxt.Text == "")
            {
                MessageBox.Show("Missing Information..!");
            }
            else
            {
                try
                {
                    qry = "update CarTbl set ";
                    qry += "RegNum='" + Regtxt.Text + "',Brand='" + BrandCMB.Text.ToString() + "',Model='" + ModelCMB.Text.ToString() + "',";
                    qry += "Status='" + StatusCMB.SelectedItem.ToString() + "',Price=" + Pricetxt.Text + ",Color='" + ColorCMB.SelectedItem.ToString() + "',";
                    qry += "NoOfPassenger=" + Passtxt.Text + ",FuelType='" + FuelCMB.SelectedItem.ToString() + "',Permit='" + PermitCMB.SelectedItem.ToString() + "',";
                    qry += "NoOfAirBags=" + AirBagtxt.Text + ",Date='" + Date.Text + "'";
                    qry += "where CarId=" + CarIdtxt.Text + "";

                    cnn = new SqlConnection(cnstr);
                    cmd = new SqlCommand(qry, cnn);

                    cnn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Car Successfully Updated..!");
                    cnn.Close();

                    Dispaly();

                    Regtxt.Clear();
                    Pricetxt.Clear();
                    Passtxt.Clear();
                    AirBagtxt.Clear();

                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                }

            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            MainForm main = new MainForm();
            main.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dispaly();
        }

        private void Search_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string flag = "";
            if (Search.SelectedItem.ToString() == "Status")
            {
                flag = "YES";
            }
            else
            {
                flag = "NO";
            }
            string qry = "select * from CarTbl where Status = '" + flag + "'";
            cnn = new SqlConnection(cnstr);
            cmd = new SqlCommand(qry, cnn);
            cnn.Open();
            cmd.ExecuteNonQuery();
            SqlDataAdapter da = new SqlDataAdapter(qry, cnn);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            DataSet ds = new DataSet();
            da.Fill(ds);
            CarDGV.DataSource = ds.Tables[0];
            cnn.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BrandCMB_SelectedIndexChanged(object sender, EventArgs e)
        {
            fillModel();
        }

        private void CarIdtxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void StatusCMB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
