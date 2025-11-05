namespace GrocyDeskFinal
{
    partial class Inventory_Stuff_Request_Product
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inventory_Stuff_Request_Product));
            this.txtRequestedBy = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvRequestedProducts = new System.Windows.Forms.DataGridView();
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
            this.button1 = new System.Windows.Forms.Button();
            this.txtSearchProduct = new System.Windows.Forms.TextBox();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.comboBoxSearchCategory = new System.Windows.Forms.ComboBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbltime = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.FeedBack = new System.Windows.Forms.Button();
            this.btnmyprofile = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.btnnotice = new System.Windows.Forms.Button();
            this.btnemployeefeedback = new System.Windows.Forms.Button();
            this.btnemployeeattentence = new System.Windows.Forms.Button();
            this.btnemployeeinfo = new System.Windows.Forms.Button();
            this.btnproductinfo = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequestedProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtRequestedBy
            // 
            this.txtRequestedBy.Location = new System.Drawing.Point(759, 503);
            this.txtRequestedBy.Name = "txtRequestedBy";
            this.txtRequestedBy.Size = new System.Drawing.Size(193, 22);
            this.txtRequestedBy.TabIndex = 217;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(558, 500);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(142, 24);
            this.label3.TabIndex = 216;
            this.label3.Text = " Requested By :";
            // 
            // dgvRequestedProducts
            // 
            this.dgvRequestedProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequestedProducts.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.dgvRequestedProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRequestedProducts.Location = new System.Drawing.Point(432, 560);
            this.dgvRequestedProducts.Name = "dgvRequestedProducts";
            this.dgvRequestedProducts.RowHeadersWidth = 51;
            this.dgvRequestedProducts.RowTemplate.Height = 24;
            this.dgvRequestedProducts.Size = new System.Drawing.Size(987, 235);
            this.dgvRequestedProducts.TabIndex = 215;
            this.dgvRequestedProducts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRequestedProducts_CellContentClick);
            // 
            // dtpdate
            // 
            this.dtpdate.Location = new System.Drawing.Point(1077, 505);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(220, 22);
            this.dtpdate.TabIndex = 214;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(966, 503);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 24);
            this.label1.TabIndex = 213;
            this.label1.Text = "Date";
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
            this.cmbRequestCategory.Location = new System.Drawing.Point(759, 469);
            this.cmbRequestCategory.Name = "cmbRequestCategory";
            this.cmbRequestCategory.Size = new System.Drawing.Size(193, 24);
            this.cmbRequestCategory.TabIndex = 212;
            // 
            // txtRequestQuantity
            // 
            this.txtRequestQuantity.Location = new System.Drawing.Point(1077, 436);
            this.txtRequestQuantity.Name = "txtRequestQuantity";
            this.txtRequestQuantity.Size = new System.Drawing.Size(220, 22);
            this.txtRequestQuantity.TabIndex = 211;
            // 
            // txtRequestPrice
            // 
            this.txtRequestPrice.Location = new System.Drawing.Point(1077, 471);
            this.txtRequestPrice.Name = "txtRequestPrice";
            this.txtRequestPrice.Size = new System.Drawing.Size(220, 22);
            this.txtRequestPrice.TabIndex = 210;
            // 
            // txtRequestProductName
            // 
            this.txtRequestProductName.Location = new System.Drawing.Point(759, 434);
            this.txtRequestProductName.Name = "txtRequestProductName";
            this.txtRequestProductName.Size = new System.Drawing.Size(193, 22);
            this.txtRequestProductName.TabIndex = 209;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(965, 469);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 24);
            this.label5.TabIndex = 208;
            this.label5.Text = "Price";
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductName.Location = new System.Drawing.Point(549, 431);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(189, 24);
            this.lblProductName.TabIndex = 207;
            this.lblProductName.Text = " Requested Product :";
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.Location = new System.Drawing.Point(558, 466);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(89, 24);
            this.lbl.TabIndex = 206;
            this.lbl.Text = "Category";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(965, 434);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 24);
            this.label2.TabIndex = 205;
            this.label2.Text = "Quantity";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(57)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.Location = new System.Drawing.Point(801, 816);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(286, 45);
            this.button1.TabIndex = 204;
            this.button1.Text = "Submit Request";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtSearchProduct
            // 
            this.txtSearchProduct.Location = new System.Drawing.Point(759, 130);
            this.txtSearchProduct.Name = "txtSearchProduct";
            this.txtSearchProduct.Size = new System.Drawing.Size(193, 22);
            this.txtSearchProduct.TabIndex = 203;
            // 
            // dgvProducts
            // 
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(432, 184);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.RowTemplate.Height = 24;
            this.dgvProducts.Size = new System.Drawing.Size(987, 218);
            this.dgvProducts.TabIndex = 201;
            this.dgvProducts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellContentClick);
            this.dgvProducts.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgvProducts_RowPrePaint);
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
            this.comboBoxSearchCategory.Location = new System.Drawing.Point(553, 128);
            this.comboBoxSearchCategory.Name = "comboBoxSearchCategory";
            this.comboBoxSearchCategory.Size = new System.Drawing.Size(121, 24);
            this.comboBoxSearchCategory.TabIndex = 200;
            // 
            // btnFind
            // 
            this.btnFind.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFind.Location = new System.Drawing.Point(969, 128);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(144, 31);
            this.btnFind.TabIndex = 199;
            this.btnFind.Text = "Find";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(1143, 128);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(154, 32);
            this.btnRefresh.TabIndex = 198;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.panel3.Controls.Add(this.lbltime);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Location = new System.Drawing.Point(332, -5);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1247, 105);
            this.panel3.TabIndex = 219;
            // 
            // lbltime
            // 
            this.lbltime.AutoSize = true;
            this.lbltime.Font = new System.Drawing.Font("Britannic Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltime.Location = new System.Drawing.Point(1041, 53);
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.panel2.Controls.Add(this.FeedBack);
            this.panel2.Controls.Add(this.btnmyprofile);
            this.panel2.Controls.Add(this.btnlogout);
            this.panel2.Controls.Add(this.btnnotice);
            this.panel2.Controls.Add(this.btnemployeefeedback);
            this.panel2.Controls.Add(this.btnemployeeattentence);
            this.panel2.Controls.Add(this.btnemployeeinfo);
            this.panel2.Controls.Add(this.btnproductinfo);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Location = new System.Drawing.Point(0, -3);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(331, 972);
            this.panel2.TabIndex = 220;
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
            this.FeedBack.Location = new System.Drawing.Point(23, 348);
            this.FeedBack.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.FeedBack.Name = "FeedBack";
            this.FeedBack.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.FeedBack.Size = new System.Drawing.Size(269, 43);
            this.FeedBack.TabIndex = 11;
            this.FeedBack.Text = "Product Feedback";
            this.FeedBack.UseVisualStyleBackColor = false;
            this.FeedBack.Click += new System.EventHandler(this.FeedBack_Click);
            // 
            // btnmyprofile
            // 
            this.btnmyprofile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnmyprofile.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnmyprofile.FlatAppearance.BorderSize = 0;
            this.btnmyprofile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnmyprofile.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmyprofile.ForeColor = System.Drawing.Color.White;
            this.btnmyprofile.Image = ((System.Drawing.Image)(resources.GetObject("btnmyprofile.Image")));
            this.btnmyprofile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnmyprofile.Location = new System.Drawing.Point(19, 577);
            this.btnmyprofile.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnmyprofile.Name = "btnmyprofile";
            this.btnmyprofile.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnmyprofile.Size = new System.Drawing.Size(253, 50);
            this.btnmyprofile.TabIndex = 9;
            this.btnmyprofile.Text = "  My Profile";
            this.btnmyprofile.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnmyprofile.UseVisualStyleBackColor = false;
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnlogout.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnlogout.FlatAppearance.BorderSize = 0;
            this.btnlogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogout.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogout.ForeColor = System.Drawing.Color.White;
            this.btnlogout.Image = ((System.Drawing.Image)(resources.GetObject("btnlogout.Image")));
            this.btnlogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnlogout.Location = new System.Drawing.Point(19, 889);
            this.btnlogout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnlogout.Size = new System.Drawing.Size(253, 50);
            this.btnlogout.TabIndex = 8;
            this.btnlogout.Text = "  LogOut";
            this.btnlogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // btnnotice
            // 
            this.btnnotice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnnotice.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnnotice.FlatAppearance.BorderSize = 0;
            this.btnnotice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnnotice.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnotice.ForeColor = System.Drawing.Color.White;
            this.btnnotice.Image = ((System.Drawing.Image)(resources.GetObject("btnnotice.Image")));
            this.btnnotice.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnnotice.Location = new System.Drawing.Point(19, 513);
            this.btnnotice.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnnotice.Name = "btnnotice";
            this.btnnotice.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnnotice.Size = new System.Drawing.Size(253, 50);
            this.btnnotice.TabIndex = 7;
            this.btnnotice.Text = "  Notice";
            this.btnnotice.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnnotice.UseVisualStyleBackColor = false;
            this.btnnotice.Click += new System.EventHandler(this.btnnotice_Click);
            // 
            // btnemployeefeedback
            // 
            this.btnemployeefeedback.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnemployeefeedback.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnemployeefeedback.FlatAppearance.BorderSize = 0;
            this.btnemployeefeedback.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnemployeefeedback.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnemployeefeedback.ForeColor = System.Drawing.Color.White;
            this.btnemployeefeedback.Image = ((System.Drawing.Image)(resources.GetObject("btnemployeefeedback.Image")));
            this.btnemployeefeedback.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnemployeefeedback.Location = new System.Drawing.Point(23, 404);
            this.btnemployeefeedback.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnemployeefeedback.Name = "btnemployeefeedback";
            this.btnemployeefeedback.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnemployeefeedback.Size = new System.Drawing.Size(269, 50);
            this.btnemployeefeedback.TabIndex = 6;
            this.btnemployeefeedback.Text = "   Feedback";
            this.btnemployeefeedback.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnemployeefeedback.UseVisualStyleBackColor = false;
            this.btnemployeefeedback.Click += new System.EventHandler(this.btnemployeefeedback_Click);
            // 
            // btnemployeeattentence
            // 
            this.btnemployeeattentence.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnemployeeattentence.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnemployeeattentence.FlatAppearance.BorderSize = 0;
            this.btnemployeeattentence.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnemployeeattentence.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnemployeeattentence.ForeColor = System.Drawing.Color.White;
            this.btnemployeeattentence.Image = ((System.Drawing.Image)(resources.GetObject("btnemployeeattentence.Image")));
            this.btnemployeeattentence.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnemployeeattentence.Location = new System.Drawing.Point(23, 459);
            this.btnemployeeattentence.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnemployeeattentence.Name = "btnemployeeattentence";
            this.btnemployeeattentence.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnemployeeattentence.Size = new System.Drawing.Size(284, 50);
            this.btnemployeeattentence.TabIndex = 5;
            this.btnemployeeattentence.Text = "  Attentence";
            this.btnemployeeattentence.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnemployeeattentence.UseVisualStyleBackColor = false;
            this.btnemployeeattentence.Click += new System.EventHandler(this.btnemployeeattentence_Click);
            // 
            // btnemployeeinfo
            // 
            this.btnemployeeinfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnemployeeinfo.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnemployeeinfo.FlatAppearance.BorderSize = 0;
            this.btnemployeeinfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnemployeeinfo.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnemployeeinfo.ForeColor = System.Drawing.Color.White;
            this.btnemployeeinfo.Image = ((System.Drawing.Image)(resources.GetObject("btnemployeeinfo.Image")));
            this.btnemployeeinfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnemployeeinfo.Location = new System.Drawing.Point(19, 230);
            this.btnemployeeinfo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnemployeeinfo.Name = "btnemployeeinfo";
            this.btnemployeeinfo.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnemployeeinfo.Size = new System.Drawing.Size(253, 50);
            this.btnemployeeinfo.TabIndex = 4;
            this.btnemployeeinfo.Text = "  Stock Details";
            this.btnemployeeinfo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnemployeeinfo.UseVisualStyleBackColor = false;
            this.btnemployeeinfo.Click += new System.EventHandler(this.btnemployeeinfo_Click);
            // 
            // btnproductinfo
            // 
            this.btnproductinfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnproductinfo.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnproductinfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnproductinfo.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnproductinfo.ForeColor = System.Drawing.Color.White;
            this.btnproductinfo.Image = ((System.Drawing.Image)(resources.GetObject("btnproductinfo.Image")));
            this.btnproductinfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnproductinfo.Location = new System.Drawing.Point(23, 289);
            this.btnproductinfo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnproductinfo.Name = "btnproductinfo";
            this.btnproductinfo.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnproductinfo.Size = new System.Drawing.Size(253, 50);
            this.btnproductinfo.TabIndex = 3;
            this.btnproductinfo.Text = "  Request Product ";
            this.btnproductinfo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnproductinfo.UseVisualStyleBackColor = false;
            this.btnproductinfo.Click += new System.EventHandler(this.btnproductinfo_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cooper Black", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(63, 55);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(240, 32);
            this.label7.TabIndex = 1;
            this.label7.Text = "Inventory Stuff";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Cooper Black", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(13, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(166, 32);
            this.label8.TabIndex = 0;
            this.label8.Text = "WELCOME";
            // 
            // Inventory_Stuff_Request_Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1579, 937);
            this.Controls.Add(this.panel2);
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
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.comboBoxSearchCategory);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.btnRefresh);
            this.Name = "Inventory_Stuff_Request_Product";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory_Stuff_Request_Product";
            this.Load += new System.EventHandler(this.Inventory_Stuff_Request_Product_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequestedProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtRequestedBy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvRequestedProducts;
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
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtSearchProduct;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.ComboBox comboBoxSearchCategory;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbltime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button FeedBack;
        private System.Windows.Forms.Button btnmyprofile;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.Button btnnotice;
        private System.Windows.Forms.Button btnemployeefeedback;
        private System.Windows.Forms.Button btnemployeeattentence;
        private System.Windows.Forms.Button btnemployeeinfo;
        private System.Windows.Forms.Button btnproductinfo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}