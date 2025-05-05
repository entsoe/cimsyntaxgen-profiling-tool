namespace CimSyntaxGen.Option
{
    partial class DialStereosNamespaces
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonAll = new System.Windows.Forms.Button();
            this.buttonNone = new System.Windows.Forms.Button();
            this.dataGridViewStereos = new System.Windows.Forms.DataGridView();
            this.DefaultCol = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.PrefixCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StereotypeCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.URICol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelNS = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStereos)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(45, 461);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(109, 49);
            this.buttonSave.TabIndex = 0;
            this.buttonSave.Text = "Next";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(914, 461);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(109, 49);
            this.buttonCancel.TabIndex = 1;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonAll
            // 
            this.buttonAll.Location = new System.Drawing.Point(45, 388);
            this.buttonAll.Name = "buttonAll";
            this.buttonAll.Size = new System.Drawing.Size(109, 49);
            this.buttonAll.TabIndex = 2;
            this.buttonAll.Text = "All";
            this.buttonAll.UseVisualStyleBackColor = true;
            this.buttonAll.Click += new System.EventHandler(this.buttonAll_Click);
            // 
            // buttonNone
            // 
            this.buttonNone.Location = new System.Drawing.Point(171, 388);
            this.buttonNone.Name = "buttonNone";
            this.buttonNone.Size = new System.Drawing.Size(109, 49);
            this.buttonNone.TabIndex = 3;
            this.buttonNone.Text = "None";
            this.buttonNone.UseVisualStyleBackColor = true;
            this.buttonNone.Click += new System.EventHandler(this.buttonNone_Click);
            // 
            // dataGridViewStereos
            // 
            this.dataGridViewStereos.AllowUserToAddRows = false;
            this.dataGridViewStereos.AllowUserToDeleteRows = false;
            this.dataGridViewStereos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewStereos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewStereos.ColumnHeadersHeight = 34;
            this.dataGridViewStereos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewStereos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DefaultCol,
            this.PrefixCol,
            this.StereotypeCol,
            this.URICol});
            this.dataGridViewStereos.GridColor = System.Drawing.SystemColors.ActiveBorder;
            this.dataGridViewStereos.Location = new System.Drawing.Point(45, 83);
            this.dataGridViewStereos.Name = "dataGridViewStereos";
            this.dataGridViewStereos.RowHeadersWidth = 62;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridViewStereos.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewStereos.RowTemplate.Height = 28;
            this.dataGridViewStereos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dataGridViewStereos.Size = new System.Drawing.Size(978, 277);
            this.dataGridViewStereos.TabIndex = 4;
            this.dataGridViewStereos.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewStereos_CellValueChanged);
            this.dataGridViewStereos.CurrentCellDirtyStateChanged += new System.EventHandler(this.dataGridViewStereos_CurrentCellDirtyStateChanged);
            // 
            // DefaultCol
            // 
            this.DefaultCol.FillWeight = 10F;
            this.DefaultCol.HeaderText = "Default";
            this.DefaultCol.MinimumWidth = 8;
            this.DefaultCol.Name = "DefaultCol";
            // 
            // PrefixCol
            // 
            this.PrefixCol.FillWeight = 15F;
            this.PrefixCol.HeaderText = "Prefix";
            this.PrefixCol.MinimumWidth = 8;
            this.PrefixCol.Name = "PrefixCol";
            // 
            // StereotypeCol
            // 
            this.StereotypeCol.FillWeight = 20F;
            this.StereotypeCol.HeaderText = "Stereotype";
            this.StereotypeCol.MinimumWidth = 8;
            this.StereotypeCol.Name = "StereotypeCol";
            // 
            // URICol
            // 
            this.URICol.FillWeight = 55F;
            this.URICol.HeaderText = "URI";
            this.URICol.MinimumWidth = 8;
            this.URICol.Name = "URICol";
            // 
            // labelNS
            // 
            this.labelNS.AutoSize = true;
            this.labelNS.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNS.Location = new System.Drawing.Point(40, 33);
            this.labelNS.Name = "labelNS";
            this.labelNS.Size = new System.Drawing.Size(355, 25);
            this.labelNS.TabIndex = 5;
            this.labelNS.Text = "Profle Namespace linked to stereotypes";
            // 
            // DialStereosNamespaces
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1058, 543);
            this.Controls.Add(this.labelNS);
            this.Controls.Add(this.dataGridViewStereos);
            this.Controls.Add(this.buttonNone);
            this.Controls.Add(this.buttonAll);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonSave);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "DialStereosNamespaces";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Namespaces & Stereotypes";
            this.TopMost = true;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.DialStereosNamespaces_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStereos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonAll;
        private System.Windows.Forms.Button buttonNone;
        private System.Windows.Forms.DataGridView dataGridViewStereos;
        private System.Windows.Forms.Label labelNS;
        private System.Windows.Forms.DataGridViewCheckBoxColumn DefaultCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrefixCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn StereotypeCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn URICol;
    }
}