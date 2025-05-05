namespace CimSyntaxGen.JsonGeneration
{
    partial class DialCodelistExportToJson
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
            this.labelDir = new System.Windows.Forms.Label();
            this.labelFilename = new System.Windows.Forms.Label();
            this.textBoxDir = new System.Windows.Forms.TextBox();
            this.textBoxFilename = new System.Windows.Forms.TextBox();
            this.buttonDir = new System.Windows.Forms.Button();
            this.buttonExport = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxSchemaId = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxSchemaRef = new System.Windows.Forms.TextBox();
            this.textBoxLocalCodelist = new System.Windows.Forms.TextBox();
            this.labelLocalCodelistFile = new System.Windows.Forms.Label();
            this.buttonLocalCodelist = new System.Windows.Forms.Button();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // labelDir
            // 
            this.labelDir.AutoSize = true;
            this.labelDir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDir.Location = new System.Drawing.Point(34, 80);
            this.labelDir.Name = "labelDir";
            this.labelDir.Size = new System.Drawing.Size(89, 25);
            this.labelDir.TabIndex = 0;
            this.labelDir.Text = "Directory";
            // 
            // labelFilename
            // 
            this.labelFilename.AutoSize = true;
            this.labelFilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFilename.Location = new System.Drawing.Point(34, 128);
            this.labelFilename.Name = "labelFilename";
            this.labelFilename.Size = new System.Drawing.Size(100, 25);
            this.labelFilename.TabIndex = 1;
            this.labelFilename.Text = "File Name";
            // 
            // textBoxDir
            // 
            this.textBoxDir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxDir.Location = new System.Drawing.Point(298, 77);
            this.textBoxDir.Name = "textBoxDir";
            this.textBoxDir.Size = new System.Drawing.Size(856, 30);
            this.textBoxDir.TabIndex = 2;
            this.textBoxDir.TextChanged += new System.EventHandler(this.textBoxDir_TextChanged);
            // 
            // textBoxFilename
            // 
            this.textBoxFilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxFilename.Location = new System.Drawing.Point(298, 125);
            this.textBoxFilename.Name = "textBoxFilename";
            this.textBoxFilename.Size = new System.Drawing.Size(856, 30);
            this.textBoxFilename.TabIndex = 3;
            this.textBoxFilename.TextChanged += new System.EventHandler(this.textBoxFilename_TextChanged);
            // 
            // buttonDir
            // 
            this.buttonDir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDir.Location = new System.Drawing.Point(1185, 72);
            this.buttonDir.Name = "buttonDir";
            this.buttonDir.Size = new System.Drawing.Size(104, 43);
            this.buttonDir.TabIndex = 4;
            this.buttonDir.Text = ". . .";
            this.buttonDir.UseVisualStyleBackColor = true;
            this.buttonDir.Click += new System.EventHandler(this.buttonDir_Click);
            // 
            // buttonExport
            // 
            this.buttonExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExport.Location = new System.Drawing.Point(36, 281);
            this.buttonExport.Name = "buttonExport";
            this.buttonExport.Size = new System.Drawing.Size(105, 43);
            this.buttonExport.TabIndex = 5;
            this.buttonExport.Text = "Export";
            this.buttonExport.UseVisualStyleBackColor = true;
            this.buttonExport.Click += new System.EventHandler(this.buttonExport_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCancel.Location = new System.Drawing.Point(1185, 281);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(104, 43);
            this.buttonCancel.TabIndex = 6;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 230);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 25);
            this.label1.TabIndex = 7;
            this.label1.Text = "JSON Codelist ID";
            // 
            // textBoxSchemaId
            // 
            this.textBoxSchemaId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxSchemaId.Location = new System.Drawing.Point(298, 227);
            this.textBoxSchemaId.Name = "textBoxSchemaId";
            this.textBoxSchemaId.Size = new System.Drawing.Size(856, 30);
            this.textBoxSchemaId.TabIndex = 8;
            this.textBoxSchemaId.TextChanged += new System.EventHandler(this.textBoxSchemaId_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(34, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(255, 25);
            this.label2.TabIndex = 9;
            this.label2.Text = "Codelist Schema Reference";
            // 
            // textBoxSchemaRef
            // 
            this.textBoxSchemaRef.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxSchemaRef.Location = new System.Drawing.Point(298, 32);
            this.textBoxSchemaRef.Name = "textBoxSchemaRef";
            this.textBoxSchemaRef.Size = new System.Drawing.Size(856, 30);
            this.textBoxSchemaRef.TabIndex = 10;
            this.textBoxSchemaRef.TextChanged += new System.EventHandler(this.textBoxSchemaRef_TextChanged);
            // 
            // textBoxLocalCodelist
            // 
            this.textBoxLocalCodelist.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxLocalCodelist.Location = new System.Drawing.Point(298, 175);
            this.textBoxLocalCodelist.Name = "textBoxLocalCodelist";
            this.textBoxLocalCodelist.Size = new System.Drawing.Size(856, 30);
            this.textBoxLocalCodelist.TabIndex = 11;
            this.textBoxLocalCodelist.TextChanged += new System.EventHandler(this.textBoxLocalCodelist_TextChanged);
            // 
            // labelLocalCodelistFile
            // 
            this.labelLocalCodelistFile.AutoSize = true;
            this.labelLocalCodelistFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLocalCodelistFile.Location = new System.Drawing.Point(34, 178);
            this.labelLocalCodelistFile.Name = "labelLocalCodelistFile";
            this.labelLocalCodelistFile.Size = new System.Drawing.Size(171, 25);
            this.labelLocalCodelistFile.TabIndex = 12;
            this.labelLocalCodelistFile.Text = "Local Codelist File";
            // 
            // buttonLocalCodelist
            // 
            this.buttonLocalCodelist.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLocalCodelist.Location = new System.Drawing.Point(1185, 170);
            this.buttonLocalCodelist.Name = "buttonLocalCodelist";
            this.buttonLocalCodelist.Size = new System.Drawing.Size(104, 40);
            this.buttonLocalCodelist.TabIndex = 13;
            this.buttonLocalCodelist.Text = ". . .";
            this.buttonLocalCodelist.UseVisualStyleBackColor = true;
            this.buttonLocalCodelist.Click += new System.EventHandler(this.buttonLocalCodelist_Click);
            // 
            // DialCodelistExportToJson
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1332, 349);
            this.Controls.Add(this.buttonLocalCodelist);
            this.Controls.Add(this.labelLocalCodelistFile);
            this.Controls.Add(this.textBoxLocalCodelist);
            this.Controls.Add(this.textBoxSchemaRef);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxSchemaId);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonExport);
            this.Controls.Add(this.buttonDir);
            this.Controls.Add(this.textBoxFilename);
            this.Controls.Add(this.textBoxDir);
            this.Controls.Add(this.labelFilename);
            this.Controls.Add(this.labelDir);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "DialCodelistExportToJson";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Codelist Export to JSON";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.Label labelDir;
        private System.Windows.Forms.Label labelFilename;
        private System.Windows.Forms.TextBox textBoxDir;
        private System.Windows.Forms.TextBox textBoxFilename;
        private System.Windows.Forms.Button buttonDir;
        private System.Windows.Forms.Button buttonExport;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxSchemaId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxSchemaRef;
        private System.Windows.Forms.TextBox textBoxLocalCodelist;
        private System.Windows.Forms.Label labelLocalCodelistFile;
        private System.Windows.Forms.Button buttonLocalCodelist;
    }
}