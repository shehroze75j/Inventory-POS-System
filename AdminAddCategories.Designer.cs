namespace InventoryPoS
{
    partial class AdminAddCategories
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.addCategories_category = new System.Windows.Forms.TextBox();
            this.addCategories_btnAdd = new System.Windows.Forms.Button();
            this.addCategories_btnUpdate = new System.Windows.Forms.Button();
            this.addCategories_btnRemove = new System.Windows.Forms.Button();
            this.addCategories_btnClear = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(390, 21);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1043, 794);
            this.panel2.TabIndex = 5;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(113)))), ((int)(((byte)(73)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(19, 49);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1012, 733);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Malgun Gothic", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(23, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(151, 30);
            this.label5.TabIndex = 1;
            this.label5.Text = "All Categories";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Malgun Gothic", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Category";
            // 
            // addCategories_category
            // 
            this.addCategories_category.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.addCategories_category.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addCategories_category.Location = new System.Drawing.Point(25, 110);
            this.addCategories_category.Name = "addCategories_category";
            this.addCategories_category.Size = new System.Drawing.Size(325, 30);
            this.addCategories_category.TabIndex = 1;
            // 
            // addCategories_btnAdd
            // 
            this.addCategories_btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(113)))), ((int)(((byte)(73)))));
            this.addCategories_btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addCategories_btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addCategories_btnAdd.ForeColor = System.Drawing.Color.White;
            this.addCategories_btnAdd.Location = new System.Drawing.Point(25, 174);
            this.addCategories_btnAdd.Name = "addCategories_btnAdd";
            this.addCategories_btnAdd.Size = new System.Drawing.Size(118, 54);
            this.addCategories_btnAdd.TabIndex = 8;
            this.addCategories_btnAdd.Text = "Add";
            this.addCategories_btnAdd.UseVisualStyleBackColor = false;
            this.addCategories_btnAdd.Click += new System.EventHandler(this.addCategories_btnAdd_Click);
            // 
            // addCategories_btnUpdate
            // 
            this.addCategories_btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(113)))), ((int)(((byte)(73)))));
            this.addCategories_btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addCategories_btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addCategories_btnUpdate.ForeColor = System.Drawing.Color.White;
            this.addCategories_btnUpdate.Location = new System.Drawing.Point(232, 174);
            this.addCategories_btnUpdate.Name = "addCategories_btnUpdate";
            this.addCategories_btnUpdate.Size = new System.Drawing.Size(118, 54);
            this.addCategories_btnUpdate.TabIndex = 9;
            this.addCategories_btnUpdate.Text = "Update";
            this.addCategories_btnUpdate.UseVisualStyleBackColor = false;
            this.addCategories_btnUpdate.Click += new System.EventHandler(this.addCategories_btnUpdate_Click);
            // 
            // addCategories_btnRemove
            // 
            this.addCategories_btnRemove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(113)))), ((int)(((byte)(73)))));
            this.addCategories_btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addCategories_btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addCategories_btnRemove.ForeColor = System.Drawing.Color.White;
            this.addCategories_btnRemove.Location = new System.Drawing.Point(25, 250);
            this.addCategories_btnRemove.Name = "addCategories_btnRemove";
            this.addCategories_btnRemove.Size = new System.Drawing.Size(118, 54);
            this.addCategories_btnRemove.TabIndex = 10;
            this.addCategories_btnRemove.Text = "Remove";
            this.addCategories_btnRemove.UseVisualStyleBackColor = false;
            this.addCategories_btnRemove.Click += new System.EventHandler(this.addCategories_btnRemove_Click);
            // 
            // addCategories_btnClear
            // 
            this.addCategories_btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(113)))), ((int)(((byte)(73)))));
            this.addCategories_btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addCategories_btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addCategories_btnClear.ForeColor = System.Drawing.Color.White;
            this.addCategories_btnClear.Location = new System.Drawing.Point(232, 250);
            this.addCategories_btnClear.Name = "addCategories_btnClear";
            this.addCategories_btnClear.Size = new System.Drawing.Size(118, 54);
            this.addCategories_btnClear.TabIndex = 11;
            this.addCategories_btnClear.Text = "Clear";
            this.addCategories_btnClear.UseVisualStyleBackColor = false;
            this.addCategories_btnClear.Click += new System.EventHandler(this.addCategories_btnClear_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.addCategories_btnClear);
            this.panel1.Controls.Add(this.addCategories_btnRemove);
            this.panel1.Controls.Add(this.addCategories_btnUpdate);
            this.panel1.Controls.Add(this.addCategories_btnAdd);
            this.panel1.Controls.Add(this.addCategories_category);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(3, 21);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(381, 794);
            this.panel1.TabIndex = 4;
            // 
            // AdminAddCategories
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "AdminAddCategories";
            this.Size = new System.Drawing.Size(1449, 843);
            this.Load += new System.EventHandler(this.AdminAddCategories_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox addCategories_category;
        private System.Windows.Forms.Button addCategories_btnAdd;
        private System.Windows.Forms.Button addCategories_btnUpdate;
        private System.Windows.Forms.Button addCategories_btnRemove;
        private System.Windows.Forms.Button addCategories_btnClear;
        private System.Windows.Forms.Panel panel1;
    }
}
