namespace GrocyDeskFinal
{
    partial class Cashier_Stock_Details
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Cashier_Stock_Details));
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnFind = new System.Windows.Forms.Button();
            this.comboBoxSearchCategory = new System.Windows.Forms.ComboBox();
            this.btnLowStock = new System.Windows.Forms.Button();
            this.txtSearchProduct = new System.Windows.Forms.TextBox();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbRequestCategory = new System.Windows.Forms.ComboBox();
            this.txtRequestQuantity = new System.Windows.Forms.TextBox();
            this.txtRequestPrice = new System.Windows.Forms.TextBox();
            this.txtRequestProductName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lbl = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvRequestedProducts = new System.Windows.Forms.DataGridView();
            this.txtRequestedBy = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbltime = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.Dahbbutton = new System.Windows.Forms.Button();
            this.LogOut = new System.Windows.Forms.Button();
            this.NoticeBoard = new System.Windows.Forms.Button();
            this.btnmyprofile = new System.Windows.Forms.Button();
            this.FeedBack = new System.Windows.Forms.Button();
            this.SlHistory = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequestedProducts)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(1165, 126);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(155, 32);
            this.btnRefresh.TabIndex = 163;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnFind
            // 
            this.btnFind.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFind.Location = new System.Drawing.Point(978, 128);
            this.btnFind.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(112, 31);
            this.btnFind.TabIndex = 164;
            this.btnFind.Text = "Find";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // comboBoxSearchCategory
            // 
            this.comboBoxSearchCategory.FormattingEnabled = true;
            this.comboBoxSearchCategory.Items.AddRange(new object[] {
            "Fruits",
            "Vegetables",
            "Meat",
            "Fish",
            "Household Essentials",
            "Dairy",
            "Snacks",
            "Beverages",
            "Frozen Items",
            "Baby Products",
            "Stationery"});
            this.comboBoxSearchCategory.Location = new System.Drawing.Point(528, 128);
            this.comboBoxSearchCategory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxSearchCategory.Name = "comboBoxSearchCategory";
            this.comboBoxSearchCategory.Size = new System.Drawing.Size(121, 24);
            this.comboBoxSearchCategory.TabIndex = 165;
            // 
            // btnLowStock
            // 
            this.btnLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnLowStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLowStock.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLowStock.Location = new System.Drawing.Point(743, 424);
            this.btnLowStock.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLowStock.Name = "btnLowStock";
            this.btnLowStock.Size = new System.Drawing.Size(444, 39);
            this.btnLowStock.TabIndex = 170;
            this.btnLowStock.Text = "⚠️ Low Stock Alert";
            this.btnLowStock.UseVisualStyleBackColor = false;
            this.btnLowStock.Click += new System.EventHandler(this.btnLowStock_Click);
            // 
            // txtSearchProduct
            // 
            this.txtSearchProduct.Location = new System.Drawing.Point(743, 128);
            this.txtSearchProduct.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSearchProduct.Name = "txtSearchProduct";
            this.txtSearchProduct.Size = new System.Drawing.Size(169, 22);
            this.txtSearchProduct.TabIndex = 178;
            this.txtSearchProduct.TextChanged += new System.EventHandler(this.txtProductName_TextChanged);
            // 
            // dgvProducts
            // 
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(430, 184);
            this.dgvProducts.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.RowTemplate.Height = 24;
            this.dgvProducts.Size = new System.Drawing.Size(1064, 236);
            this.dgvProducts.TabIndex = 166;
            this.dgvProducts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellContentClick);
            this.dgvProducts.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgvProducts_RowPrePaint);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.Location = new System.Drawing.Point(836, 855);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(267, 45);
            this.button1.TabIndex = 183;
            this.button1.Text = "Submit Request";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dtpdate
            // 
            this.dtpdate.Location = new System.Drawing.Point(1129, 570);
            this.dtpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(191, 22);
            this.dtpdate.TabIndex = 194;
            this.dtpdate.ValueChanged += new System.EventHandler(this.dtpdate_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1008, 564);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 25);
            this.label1.TabIndex = 193;
            this.label1.Text = "Date";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // cmbRequestCategory
            // 
            this.cmbRequestCategory.FormattingEnabled = true;
            this.cmbRequestCategory.Items.AddRange(new object[] {
            "Fruits",
            "Vegetables",
            "Meat",
            "Fish",
            "Household Essentials",
            "Dairy",
            "Snacks",
            "Beverages",
            "Frozen Items",
            "Baby Products",
            "Stationery"});
            this.cmbRequestCategory.Location = new System.Drawing.Point(743, 522);
            this.cmbRequestCategory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbRequestCategory.Name = "cmbRequestCategory";
            this.cmbRequestCategory.Size = new System.Drawing.Size(169, 24);
            this.cmbRequestCategory.TabIndex = 192;
            this.cmbRequestCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategoryEntry_SelectedIndexChanged);
            // 
            // txtRequestQuantity
            // 
            this.txtRequestQuantity.Location = new System.Drawing.Point(1129, 479);
            this.txtRequestQuantity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtRequestQuantity.Name = "txtRequestQuantity";
            this.txtRequestQuantity.Size = new System.Drawing.Size(191, 22);
            this.txtRequestQuantity.TabIndex = 191;
            this.txtRequestQuantity.TextChanged += new System.EventHandler(this.txtQuantity_TextChanged);
            // 
            // txtRequestPrice
            // 
            this.txtRequestPrice.Location = new System.Drawing.Point(1129, 521);
            this.txtRequestPrice.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtRequestPrice.Name = "txtRequestPrice";
            this.txtRequestPrice.Size = new System.Drawing.Size(191, 22);
            this.txtRequestPrice.TabIndex = 190;
            this.txtRequestPrice.TextChanged += new System.EventHandler(this.txtPrice_TextChanged);
            // 
            // txtRequestProductName
            // 
            this.txtRequestProductName.Location = new System.Drawing.Point(743, 480);
            this.txtRequestProductName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtRequestProductName.Name = "txtRequestProductName";
            this.txtRequestProductName.Size = new System.Drawing.Size(169, 22);
            this.txtRequestProductName.TabIndex = 189;
            this.txtRequestProductName.TextChanged += new System.EventHandler(this.txtProdName_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1005, 518);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 25);
            this.label5.TabIndex = 188;
            this.label5.Text = "Price";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductName.Location = new System.Drawing.Point(523, 476);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(194, 25);
            this.lblProductName.TabIndex = 187;
            this.lblProductName.Text = " Requested Product :";
            this.lblProductName.Click += new System.EventHandler(this.lblProductName_Click);
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.Location = new System.Drawing.Point(523, 518);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(92, 25);
            this.lbl.TabIndex = 186;
            this.lbl.Text = "Category";
            this.lbl.Click += new System.EventHandler(this.lbl_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1005, 476);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 25);
            this.label2.TabIndex = 185;
            this.label2.Text = "Quantity";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // dgvRequestedProducts
            // 
            this.dgvRequestedProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequestedProducts.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.dgvRequestedProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRequestedProducts.Location = new System.Drawing.Point(430, 619);
            this.dgvRequestedProducts.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvRequestedProducts.Name = "dgvRequestedProducts";
            this.dgvRequestedProducts.RowHeadersWidth = 51;
            this.dgvRequestedProducts.RowTemplate.Height = 24;
            this.dgvRequestedProducts.Size = new System.Drawing.Size(1064, 220);
            this.dgvRequestedProducts.TabIndex = 195;
            this.dgvRequestedProducts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRequestedProducts_CellContentClick);
            // 
            // txtRequestedBy
            // 
            this.txtRequestedBy.Location = new System.Drawing.Point(743, 568);
            this.txtRequestedBy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtRequestedBy.Name = "txtRequestedBy";
            this.txtRequestedBy.Size = new System.Drawing.Size(169, 22);
            this.txtRequestedBy.TabIndex = 197;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(523, 568);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 25);
            this.label3.TabIndex = 196;
            this.label3.Text = " Requested By :";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.panel3.Controls.Add(this.lbltime);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Location = new System.Drawing.Point(330, -7);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1251, 105);
            this.panel3.TabIndex = 199;
            // 
            // lbltime
            // 
            this.lbltime.AutoSize = true;
            this.lbltime.Font = new System.Drawing.Font("Britannic Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltime.Location = new System.Drawing.Point(1032, 51);
            this.lbltime.Name = "lbltime";
            this.lbltime.Size = new System.Drawing.Size(132, 31);
            this.lbltime.TabIndex = 3;
            this.lbltime.Text = "00:00:00";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cooper Black", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(903, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 42);
            this.label4.TabIndex = 2;
            this.label4.Text = "Time :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cooper Black", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(93, 32);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(226, 42);
            this.label6.TabIndex = 1;
            this.label6.Text = "GrocyDesk";
            // 
            // panel4
            // 
            this.panel4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel4.BackgroundImage")));
            this.panel4.Location = new System.Drawing.Point(19, 14);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(69, 74);
            this.panel4.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.Dahbbutton);
            this.panel1.Controls.Add(this.LogOut);
            this.panel1.Controls.Add(this.NoticeBoard);
            this.panel1.Controls.Add(this.btnmyprofile);
            this.panel1.Controls.Add(this.FeedBack);
            this.panel1.Controls.Add(this.SlHistory);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Location = new System.Drawing.Point(-6, -6);
            this.panel1.Margin = new System.Windows.Forms.Padding(1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(339, 956);
            this.panel1.TabIndex = 224;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(44, 439);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.button2.Size = new System.Drawing.Size(212, 43);
            this.button2.TabIndex = 223;
            this.button2.Text = "Attendees ";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(44, 363);
            this.button3.Margin = new System.Windows.Forms.Padding(0);
            this.button3.Name = "button3";
            this.button3.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.button3.Size = new System.Drawing.Size(239, 43);
            this.button3.TabIndex = 222;
            this.button3.Text = "  Stock details";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // Dahbbutton
            // 
            this.Dahbbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.Dahbbutton.FlatAppearance.BorderSize = 0;
            this.Dahbbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Dahbbutton.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dahbbutton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Dahbbutton.Image = ((System.Drawing.Image)(resources.GetObject("Dahbbutton.Image")));
            this.Dahbbutton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Dahbbutton.Location = new System.Drawing.Point(44, 213);
            this.Dahbbutton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Dahbbutton.Name = "Dahbbutton";
            this.Dahbbutton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.Dahbbutton.Size = new System.Drawing.Size(249, 43);
            this.Dahbbutton.TabIndex = 4;
            this.Dahbbutton.Text = "Dashboard";
            this.Dahbbutton.UseVisualStyleBackColor = false;
            this.Dahbbutton.Click += new System.EventHandler(this.Dahbbutton_Click);
            // 
            // LogOut
            // 
            this.LogOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.LogOut.FlatAppearance.BorderSize = 0;
            this.LogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LogOut.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LogOut.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.LogOut.Image = ((System.Drawing.Image)(resources.GetObject("LogOut.Image")));
            this.LogOut.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LogOut.Location = new System.Drawing.Point(17, 870);
            this.LogOut.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.LogOut.Name = "LogOut";
            this.LogOut.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.LogOut.Size = new System.Drawing.Size(185, 34);
            this.LogOut.TabIndex = 2;
            this.LogOut.Text = "LogOut";
            this.LogOut.UseVisualStyleBackColor = false;
            this.LogOut.Click += new System.EventHandler(this.LogOut_Click);
            // 
            // NoticeBoard
            // 
            this.NoticeBoard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.NoticeBoard.FlatAppearance.BorderSize = 0;
            this.NoticeBoard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NoticeBoard.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NoticeBoard.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.NoticeBoard.Image = ((System.Drawing.Image)(resources.GetObject("NoticeBoard.Image")));
            this.NoticeBoard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NoticeBoard.Location = new System.Drawing.Point(40, 613);
            this.NoticeBoard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.NoticeBoard.Name = "NoticeBoard";
            this.NoticeBoard.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.NoticeBoard.Size = new System.Drawing.Size(243, 43);
            this.NoticeBoard.TabIndex = 2;
            this.NoticeBoard.Text = "Notice Board";
            this.NoticeBoard.UseVisualStyleBackColor = false;
            this.NoticeBoard.Click += new System.EventHandler(this.NoticeBoard_Click);
            // 
            // btnmyprofile
            // 
            this.btnmyprofile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnmyprofile.FlatAppearance.BorderSize = 0;
            this.btnmyprofile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnmyprofile.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmyprofile.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnmyprofile.Image = ((System.Drawing.Image)(resources.GetObject("btnmyprofile.Image")));
            this.btnmyprofile.Location = new System.Drawing.Point(36, 694);
            this.btnmyprofile.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnmyprofile.Name = "btnmyprofile";
            this.btnmyprofile.Size = new System.Drawing.Size(245, 43);
            this.btnmyprofile.TabIndex = 221;
            this.btnmyprofile.Text = "  My profile";
            this.btnmyprofile.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnmyprofile.UseVisualStyleBackColor = false;
            this.btnmyprofile.Click += new System.EventHandler(this.btnmyprofile_Click);
            // 
            // FeedBack
            // 
            this.FeedBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.FeedBack.FlatAppearance.BorderSize = 0;
            this.FeedBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FeedBack.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FeedBack.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.FeedBack.Image = ((System.Drawing.Image)(resources.GetObject("FeedBack.Image")));
            this.FeedBack.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.FeedBack.Location = new System.Drawing.Point(44, 522);
            this.FeedBack.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.FeedBack.Name = "FeedBack";
            this.FeedBack.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.FeedBack.Size = new System.Drawing.Size(212, 43);
            this.FeedBack.TabIndex = 2;
            this.FeedBack.Text = "Feedback";
            this.FeedBack.UseVisualStyleBackColor = false;
            this.FeedBack.Click += new System.EventHandler(this.FeedBack_Click);
            // 
            // SlHistory
            // 
            this.SlHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.SlHistory.FlatAppearance.BorderSize = 0;
            this.SlHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SlHistory.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SlHistory.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.SlHistory.Image = ((System.Drawing.Image)(resources.GetObject("SlHistory.Image")));
            this.SlHistory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SlHistory.Location = new System.Drawing.Point(44, 292);
            this.SlHistory.Margin = new System.Windows.Forms.Padding(0);
            this.SlHistory.Name = "SlHistory";
            this.SlHistory.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.SlHistory.Size = new System.Drawing.Size(239, 43);
            this.SlHistory.TabIndex = 3;
            this.SlHistory.Text = "Sales History";
            this.SlHistory.UseVisualStyleBackColor = false;
            this.SlHistory.Click += new System.EventHandler(this.SlHistory_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cooper Black", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label7.Location = new System.Drawing.Point(100, 50);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(125, 26);
            this.label7.TabIndex = 2;
            this.label7.Text = "CASHIER";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Cooper Black", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label8.Location = new System.Drawing.Point(12, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(138, 26);
            this.label8.TabIndex = 0;
            this.label8.Text = "WELCOME";
            // 
            // Cashier_Stock_Details
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1579, 937);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.txtRequestedBy);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvRequestedProducts);
            this.Controls.Add(this.dtpdate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbRequestCategory);
            this.Controls.Add(this.txtRequestQuantity);
            this.Controls.Add(this.txtRequestPrice);
            this.Controls.Add(this.txtRequestProductName);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtSearchProduct);
            this.Controls.Add(this.btnLowStock);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.comboBoxSearchCategory);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.btnRefresh);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Cashier_Stock_Details";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cashier_Stock_Details";
            this.Load += new System.EventHandler(this.Cashier_Stock_Details_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequestedProducts)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.ComboBox comboBoxSearchCategory;
        private System.Windows.Forms.Button btnLowStock;
        private System.Windows.Forms.TextBox txtSearchProduct;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbRequestCategory;
        private System.Windows.Forms.TextBox txtRequestQuantity;
        private System.Windows.Forms.TextBox txtRequestPrice;
        private System.Windows.Forms.TextBox txtRequestProductName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvRequestedProducts;
        private System.Windows.Forms.TextBox txtRequestedBy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbltime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button Dahbbutton;
        private System.Windows.Forms.Button LogOut;
        private System.Windows.Forms.Button NoticeBoard;
        private System.Windows.Forms.Button btnmyprofile;
        private System.Windows.Forms.Button FeedBack;
        private System.Windows.Forms.Button SlHistory;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}