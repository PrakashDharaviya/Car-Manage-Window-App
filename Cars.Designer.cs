namespace CarRental
{
    partial class Cars
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Cars));
            this.Cdelete = new System.Windows.Forms.Button();
            this.Cedit = new System.Windows.Forms.Button();
            this.Cadd = new System.Windows.Forms.Button();
            this.CarDGV = new System.Windows.Forms.DataGridView();
            this.carIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.regNumDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.brandDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.modelDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colorDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noOfPassengerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fuelTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.permitDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noOfAirBagsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.carTblBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.db_CarRentalCAR = new CarRental.db_CarRentalCAR();
            this.Regtxt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.Pricetxt = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.StatusCMB = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.Search = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.CarIdtxt = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.BrandCMB = new System.Windows.Forms.ComboBox();
            this.ModelCMB = new System.Windows.Forms.ComboBox();
            this.label17 = new System.Windows.Forms.Label();
            this.ColorCMB = new System.Windows.Forms.ComboBox();
            this.Passtxt = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.PermitCMB = new System.Windows.Forms.ComboBox();
            this.Date = new System.Windows.Forms.DateTimePicker();
            this.label15 = new System.Windows.Forms.Label();
            this.AirBagtxt = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.FuelCMB = new System.Windows.Forms.ComboBox();
            this.carTblTableAdapter = new CarRental.db_CarRentalCARTableAdapters.CarTblTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.CarDGV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.carTblBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.db_CarRentalCAR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // Cdelete
            // 
            this.Cdelete.BackColor = System.Drawing.Color.Gray;
            this.Cdelete.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cdelete.Location = new System.Drawing.Point(368, 816);
            this.Cdelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Cdelete.Name = "Cdelete";
            this.Cdelete.Size = new System.Drawing.Size(113, 49);
            this.Cdelete.TabIndex = 26;
            this.Cdelete.Text = "DELETE";
            this.Cdelete.UseVisualStyleBackColor = false;
            this.Cdelete.Click += new System.EventHandler(this.Cdelete_Click);
            // 
            // Cedit
            // 
            this.Cedit.BackColor = System.Drawing.Color.Gray;
            this.Cedit.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cedit.Location = new System.Drawing.Point(219, 816);
            this.Cedit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Cedit.Name = "Cedit";
            this.Cedit.Size = new System.Drawing.Size(125, 47);
            this.Cedit.TabIndex = 25;
            this.Cedit.Text = "UPDATE";
            this.Cedit.UseVisualStyleBackColor = false;
            this.Cedit.Click += new System.EventHandler(this.Cedit_Click);
            // 
            // Cadd
            // 
            this.Cadd.BackColor = System.Drawing.Color.Gray;
            this.Cadd.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cadd.Location = new System.Drawing.Point(88, 816);
            this.Cadd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Cadd.Name = "Cadd";
            this.Cadd.Size = new System.Drawing.Size(113, 49);
            this.Cadd.TabIndex = 24;
            this.Cadd.Text = "ADD";
            this.Cadd.UseVisualStyleBackColor = false;
            this.Cadd.Click += new System.EventHandler(this.Cadd_Click);
            // 
            // CarDGV
            // 
            this.CarDGV.AllowUserToAddRows = false;
            this.CarDGV.AllowUserToDeleteRows = false;
            this.CarDGV.AllowUserToResizeColumns = false;
            this.CarDGV.AllowUserToResizeRows = false;
            this.CarDGV.AutoGenerateColumns = false;
            this.CarDGV.BackgroundColor = System.Drawing.Color.LightSlateGray;
            this.CarDGV.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.CarDGV.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Gray;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Gray;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.CarDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.CarDGV.ColumnHeadersHeight = 35;
            this.CarDGV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.carIdDataGridViewTextBoxColumn,
            this.regNumDataGridViewTextBoxColumn,
            this.brandDataGridViewTextBoxColumn,
            this.modelDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn,
            this.priceDataGridViewTextBoxColumn,
            this.colorDataGridViewTextBoxColumn,
            this.noOfPassengerDataGridViewTextBoxColumn,
            this.fuelTypeDataGridViewTextBoxColumn,
            this.permitDataGridViewTextBoxColumn,
            this.noOfAirBagsDataGridViewTextBoxColumn,
            this.dateDataGridViewTextBoxColumn});
            this.CarDGV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CarDGV.DataSource = this.carTblBindingSource;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.InfoText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.CarDGV.DefaultCellStyle = dataGridViewCellStyle4;
            this.CarDGV.EnableHeadersVisualStyles = false;
            this.CarDGV.GridColor = System.Drawing.Color.Silver;
            this.CarDGV.Location = new System.Drawing.Point(511, 272);
            this.CarDGV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CarDGV.Name = "CarDGV";
            this.CarDGV.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.CarDGV.RowHeadersVisible = false;
            this.CarDGV.RowTemplate.Height = 24;
            this.CarDGV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.CarDGV.Size = new System.Drawing.Size(1254, 532);
            this.CarDGV.TabIndex = 23;
            this.CarDGV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.CarDGV_CellContentClick);
            // 
            // carIdDataGridViewTextBoxColumn
            // 
            this.carIdDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.carIdDataGridViewTextBoxColumn.DataPropertyName = "CarId";
            this.carIdDataGridViewTextBoxColumn.HeaderText = "ID";
            this.carIdDataGridViewTextBoxColumn.Name = "carIdDataGridViewTextBoxColumn";
            this.carIdDataGridViewTextBoxColumn.ReadOnly = true;
            this.carIdDataGridViewTextBoxColumn.Width = 45;
            // 
            // regNumDataGridViewTextBoxColumn
            // 
            this.regNumDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.regNumDataGridViewTextBoxColumn.DataPropertyName = "RegNum";
            this.regNumDataGridViewTextBoxColumn.HeaderText = "REGNUM";
            this.regNumDataGridViewTextBoxColumn.Name = "regNumDataGridViewTextBoxColumn";
            this.regNumDataGridViewTextBoxColumn.Width = 93;
            // 
            // brandDataGridViewTextBoxColumn
            // 
            this.brandDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.brandDataGridViewTextBoxColumn.DataPropertyName = "Brand";
            this.brandDataGridViewTextBoxColumn.HeaderText = "BRAND";
            this.brandDataGridViewTextBoxColumn.Name = "brandDataGridViewTextBoxColumn";
            this.brandDataGridViewTextBoxColumn.Width = 80;
            // 
            // modelDataGridViewTextBoxColumn
            // 
            this.modelDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.modelDataGridViewTextBoxColumn.DataPropertyName = "Model";
            this.modelDataGridViewTextBoxColumn.HeaderText = "MODEL";
            this.modelDataGridViewTextBoxColumn.Name = "modelDataGridViewTextBoxColumn";
            this.modelDataGridViewTextBoxColumn.Width = 81;
            // 
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "STATUS";
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            this.statusDataGridViewTextBoxColumn.Width = 87;
            // 
            // priceDataGridViewTextBoxColumn
            // 
            this.priceDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.priceDataGridViewTextBoxColumn.DataPropertyName = "Price";
            this.priceDataGridViewTextBoxColumn.HeaderText = "PRICE";
            this.priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            this.priceDataGridViewTextBoxColumn.Width = 72;
            // 
            // colorDataGridViewTextBoxColumn
            // 
            this.colorDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colorDataGridViewTextBoxColumn.DataPropertyName = "Color";
            this.colorDataGridViewTextBoxColumn.HeaderText = "COLOR";
            this.colorDataGridViewTextBoxColumn.Name = "colorDataGridViewTextBoxColumn";
            this.colorDataGridViewTextBoxColumn.Width = 81;
            // 
            // noOfPassengerDataGridViewTextBoxColumn
            // 
            this.noOfPassengerDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.noOfPassengerDataGridViewTextBoxColumn.DataPropertyName = "NoOfPassenger";
            this.noOfPassengerDataGridViewTextBoxColumn.HeaderText = "PASSENGER";
            this.noOfPassengerDataGridViewTextBoxColumn.Name = "noOfPassengerDataGridViewTextBoxColumn";
            this.noOfPassengerDataGridViewTextBoxColumn.Width = 117;
            // 
            // fuelTypeDataGridViewTextBoxColumn
            // 
            this.fuelTypeDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.fuelTypeDataGridViewTextBoxColumn.DataPropertyName = "FuelType";
            this.fuelTypeDataGridViewTextBoxColumn.HeaderText = "FUELTYPE";
            this.fuelTypeDataGridViewTextBoxColumn.Name = "fuelTypeDataGridViewTextBoxColumn";
            this.fuelTypeDataGridViewTextBoxColumn.Width = 103;
            // 
            // permitDataGridViewTextBoxColumn
            // 
            this.permitDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.permitDataGridViewTextBoxColumn.DataPropertyName = "Permit";
            this.permitDataGridViewTextBoxColumn.HeaderText = "PERMIT";
            this.permitDataGridViewTextBoxColumn.Name = "permitDataGridViewTextBoxColumn";
            this.permitDataGridViewTextBoxColumn.Width = 83;
            // 
            // noOfAirBagsDataGridViewTextBoxColumn
            // 
            this.noOfAirBagsDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.noOfAirBagsDataGridViewTextBoxColumn.DataPropertyName = "NoOfAirBags";
            this.noOfAirBagsDataGridViewTextBoxColumn.HeaderText = "AIRBAGS";
            this.noOfAirBagsDataGridViewTextBoxColumn.Name = "noOfAirBagsDataGridViewTextBoxColumn";
            this.noOfAirBagsDataGridViewTextBoxColumn.Width = 92;
            // 
            // dateDataGridViewTextBoxColumn
            // 
            this.dateDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dateDataGridViewTextBoxColumn.DataPropertyName = "Date";
            this.dateDataGridViewTextBoxColumn.HeaderText = "DATE";
            this.dateDataGridViewTextBoxColumn.Name = "dateDataGridViewTextBoxColumn";
            this.dateDataGridViewTextBoxColumn.Width = 69;
            // 
            // carTblBindingSource
            // 
            this.carTblBindingSource.DataMember = "CarTbl";
            this.carTblBindingSource.DataSource = this.db_CarRentalCAR;
            // 
            // db_CarRentalCAR
            // 
            this.db_CarRentalCAR.DataSetName = "db_CarRentalCAR";
            this.db_CarRentalCAR.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // Regtxt
            // 
            this.Regtxt.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Regtxt.Location = new System.Drawing.Point(205, 235);
            this.Regtxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Regtxt.Name = "Regtxt";
            this.Regtxt.Size = new System.Drawing.Size(252, 38);
            this.Regtxt.TabIndex = 20;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(95, 343);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 32);
            this.label5.TabIndex = 19;
            this.label5.Text = "Model :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(93, 289);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 32);
            this.label4.TabIndex = 18;
            this.label4.Text = "Brand :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(88, 236);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(103, 32);
            this.label8.TabIndex = 17;
            this.label8.Text = "RegNo :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cambria", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1069, 177);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(131, 38);
            this.label3.TabIndex = 16;
            this.label3.Text = "Car List";
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Gray;
            this.button4.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(227, 868);
            this.button4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(113, 44);
            this.button4.TabIndex = 27;
            this.button4.Text = "BACK";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click_1);
            // 
            // Pricetxt
            // 
            this.Pricetxt.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Pricetxt.Location = new System.Drawing.Point(205, 391);
            this.Pricetxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Pricetxt.Name = "Pricetxt";
            this.Pricetxt.Size = new System.Drawing.Size(252, 38);
            this.Pricetxt.TabIndex = 29;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(107, 393);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 32);
            this.label7.TabIndex = 28;
            this.label7.Text = "Price :";
            // 
            // StatusCMB
            // 
            this.StatusCMB.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StatusCMB.FormattingEnabled = true;
            this.StatusCMB.Items.AddRange(new object[] {
            "YES",
            "NO"});
            this.StatusCMB.Location = new System.Drawing.Point(205, 442);
            this.StatusCMB.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.StatusCMB.Name = "StatusCMB";
            this.StatusCMB.Size = new System.Drawing.Size(252, 38);
            this.StatusCMB.TabIndex = 30;
            this.StatusCMB.SelectedIndexChanged += new System.EventHandler(this.StatusCMB_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(95, 444);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(99, 32);
            this.label9.TabIndex = 31;
            this.label9.Text = "Status :";
            // 
            // Search
            // 
            this.Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Search.FormattingEnabled = true;
            this.Search.Items.AddRange(new object[] {
            "Availabel",
            "Rented"});
            this.Search.Location = new System.Drawing.Point(959, 225);
            this.Search.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(252, 39);
            this.Search.TabIndex = 33;
            this.Search.SelectionChangeCommitted += new System.EventHandler(this.Search_SelectionChangeCommitted);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Gray;
            this.button1.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(1213, 222);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(113, 47);
            this.button1.TabIndex = 34;
            this.button1.Text = "Refresh";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1821, 174);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 35;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Silver;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1793, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 25);
            this.label1.TabIndex = 36;
            this.label1.Text = "X";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(0, 913);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(1821, 50);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 99;
            this.pictureBox2.TabStop = false;
            // 
            // CarIdtxt
            // 
            this.CarIdtxt.Enabled = false;
            this.CarIdtxt.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CarIdtxt.Location = new System.Drawing.Point(205, 183);
            this.CarIdtxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CarIdtxt.Name = "CarIdtxt";
            this.CarIdtxt.Size = new System.Drawing.Size(252, 38);
            this.CarIdtxt.TabIndex = 101;
            this.CarIdtxt.TextChanged += new System.EventHandler(this.CarIdtxt_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(99, 187);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(91, 32);
            this.label10.TabIndex = 100;
            this.label10.Text = "CarId :";
            // 
            // BrandCMB
            // 
            this.BrandCMB.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BrandCMB.FormattingEnabled = true;
            this.BrandCMB.Location = new System.Drawing.Point(205, 287);
            this.BrandCMB.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.BrandCMB.Name = "BrandCMB";
            this.BrandCMB.Size = new System.Drawing.Size(252, 39);
            this.BrandCMB.TabIndex = 102;
            this.BrandCMB.SelectedIndexChanged += new System.EventHandler(this.BrandCMB_SelectedIndexChanged);
            // 
            // ModelCMB
            // 
            this.ModelCMB.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ModelCMB.FormattingEnabled = true;
            this.ModelCMB.Location = new System.Drawing.Point(204, 340);
            this.ModelCMB.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ModelCMB.Name = "ModelCMB";
            this.ModelCMB.Size = new System.Drawing.Size(252, 39);
            this.ModelCMB.TabIndex = 103;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.White;
            this.label17.Location = new System.Drawing.Point(103, 498);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(89, 32);
            this.label17.TabIndex = 107;
            this.label17.Text = "Color :";
            // 
            // ColorCMB
            // 
            this.ColorCMB.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ColorCMB.FormattingEnabled = true;
            this.ColorCMB.Location = new System.Drawing.Point(205, 495);
            this.ColorCMB.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ColorCMB.Name = "ColorCMB";
            this.ColorCMB.Size = new System.Drawing.Size(252, 38);
            this.ColorCMB.TabIndex = 106;
            // 
            // Passtxt
            // 
            this.Passtxt.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Passtxt.Location = new System.Drawing.Point(207, 551);
            this.Passtxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Passtxt.Name = "Passtxt";
            this.Passtxt.Size = new System.Drawing.Size(252, 38);
            this.Passtxt.TabIndex = 105;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(48, 554);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(144, 32);
            this.label11.TabIndex = 104;
            this.label11.Text = "Passanger :";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(87, 662);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(105, 32);
            this.label16.TabIndex = 115;
            this.label16.Text = "Permit :";
            // 
            // PermitCMB
            // 
            this.PermitCMB.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PermitCMB.FormattingEnabled = true;
            this.PermitCMB.Location = new System.Drawing.Point(205, 658);
            this.PermitCMB.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.PermitCMB.Name = "PermitCMB";
            this.PermitCMB.Size = new System.Drawing.Size(252, 38);
            this.PermitCMB.TabIndex = 114;
            // 
            // Date
            // 
            this.Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Date.Location = new System.Drawing.Point(204, 767);
            this.Date.Margin = new System.Windows.Forms.Padding(4);
            this.Date.MinDate = new System.DateTime(2005, 1, 1, 0, 0, 0, 0);
            this.Date.Name = "Date";
            this.Date.Size = new System.Drawing.Size(252, 37);
            this.Date.TabIndex = 113;
            this.Date.Value = new System.DateTime(2024, 9, 17, 12, 32, 26, 0);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(109, 768);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(81, 32);
            this.label15.TabIndex = 112;
            this.label15.Text = "Date :";
            // 
            // AirBagtxt
            // 
            this.AirBagtxt.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AirBagtxt.Location = new System.Drawing.Point(205, 714);
            this.AirBagtxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.AirBagtxt.Name = "AirBagtxt";
            this.AirBagtxt.Size = new System.Drawing.Size(252, 38);
            this.AirBagtxt.TabIndex = 111;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(85, 714);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(107, 32);
            this.label14.TabIndex = 110;
            this.label14.Text = "AirBag :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(52, 608);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(140, 32);
            this.label13.TabIndex = 109;
            this.label13.Text = "Fuel Type :";
            // 
            // FuelCMB
            // 
            this.FuelCMB.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FuelCMB.FormattingEnabled = true;
            this.FuelCMB.Location = new System.Drawing.Point(204, 603);
            this.FuelCMB.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.FuelCMB.Name = "FuelCMB";
            this.FuelCMB.Size = new System.Drawing.Size(252, 38);
            this.FuelCMB.TabIndex = 108;
            // 
            // carTblTableAdapter
            // 
            this.carTblTableAdapter.ClearBeforeFill = true;
            // 
            // Cars
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.ClientSize = new System.Drawing.Size(1821, 970);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.PermitCMB);
            this.Controls.Add(this.Date);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.AirBagtxt);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.FuelCMB);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.ColorCMB);
            this.Controls.Add(this.Passtxt);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.ModelCMB);
            this.Controls.Add(this.BrandCMB);
            this.Controls.Add(this.CarIdtxt);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Search);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.StatusCMB);
            this.Controls.Add(this.Pricetxt);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.Cdelete);
            this.Controls.Add(this.Cedit);
            this.Controls.Add(this.Cadd);
            this.Controls.Add(this.CarDGV);
            this.Controls.Add(this.Regtxt);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Cars";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cars";
            this.Load += new System.EventHandler(this.Cars_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CarDGV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.carTblBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.db_CarRentalCAR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Cdelete;
        private System.Windows.Forms.Button Cedit;
        private System.Windows.Forms.Button Cadd;
        private System.Windows.Forms.DataGridView CarDGV;
        private System.Windows.Forms.TextBox Regtxt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox Pricetxt;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox StatusCMB;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox Search;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.TextBox CarIdtxt;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox BrandCMB;
        private System.Windows.Forms.ComboBox ModelCMB;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.ComboBox ColorCMB;
        private System.Windows.Forms.TextBox Passtxt;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox PermitCMB;
        private System.Windows.Forms.DateTimePicker Date;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox AirBagtxt;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox FuelCMB;
        private db_CarRentalCAR db_CarRentalCAR;
        private System.Windows.Forms.BindingSource carTblBindingSource;
        private db_CarRentalCARTableAdapters.CarTblTableAdapter carTblTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn carIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn regNumDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn brandDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn modelDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colorDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noOfPassengerDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fuelTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn permitDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noOfAirBagsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateDataGridViewTextBoxColumn;
    }
}