namespace CimSyntaxGen.AsciiDoc
{
    partial class AsciiDocExportDialog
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
            this.labelExpDir = new System.Windows.Forms.Label();
            this.textBoxExpDir = new System.Windows.Forms.TextBox();
            this.buttonExpDir = new System.Windows.Forms.Button();
            this.buttonExport = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.labelFileName = new System.Windows.Forms.Label();
            this.textBoxFilename = new System.Windows.Forms.TextBox();
            this.labelFileExtension = new System.Windows.Forms.Label();
            this.comboBoxFileExtension = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // labelExpDir
            // 
            this.labelExpDir.AutoSize = true;
            this.labelExpDir.Location = new System.Drawing.Point(34, 48);
            this.labelExpDir.Name = "labelExpDir";
            this.labelExpDir.Size = new System.Drawing.Size(122, 20);
            this.labelExpDir.TabIndex = 0;
            this.labelExpDir.Text = "Export Directory";
            // 
            // textBoxExpDir
            // 
            this.textBoxExpDir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxExpDir.Location = new System.Drawing.Point(174, 41);
            this.textBoxExpDir.Name = "textBoxExpDir";
            this.textBoxExpDir.Size = new System.Drawing.Size(480, 30);
            this.textBoxExpDir.TabIndex = 1;
            this.textBoxExpDir.TextChanged += new System.EventHandler(this.textBoxExpDir_TextChanged);
            // 
            // buttonExpDir
            // 
            this.buttonExpDir.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExpDir.Location = new System.Drawing.Point(667, 38);
            this.buttonExpDir.Name = "buttonExpDir";
            this.buttonExpDir.Size = new System.Drawing.Size(75, 36);
            this.buttonExpDir.TabIndex = 2;
            this.buttonExpDir.Text = ". . .";
            this.buttonExpDir.UseVisualStyleBackColor = true;
            this.buttonExpDir.Click += new System.EventHandler(this.buttonExpDir_Click);
            // 
            // buttonExport
            // 
            this.buttonExport.Location = new System.Drawing.Point(38, 231);
            this.buttonExport.Name = "buttonExport";
            this.buttonExport.Size = new System.Drawing.Size(97, 42);
            this.buttonExport.TabIndex = 3;
            this.buttonExport.Text = "Export";
            this.buttonExport.UseVisualStyleBackColor = true;
            this.buttonExport.Click += new System.EventHandler(this.buttonExport_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(645, 231);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(97, 42);
            this.buttonCancel.TabIndex = 4;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // labelFileName
            // 
            this.labelFileName.AutoSize = true;
            this.labelFileName.Location = new System.Drawing.Point(34, 97);
            this.labelFileName.Name = "labelFileName";
            this.labelFileName.Size = new System.Drawing.Size(74, 20);
            this.labelFileName.TabIndex = 7;
            this.labelFileName.Text = "Filename";
            // 
            // textBoxFilename
            // 
            this.textBoxFilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxFilename.Location = new System.Drawing.Point(174, 90);
            this.textBoxFilename.Name = "textBoxFilename";
            this.textBoxFilename.Size = new System.Drawing.Size(476, 30);
            this.textBoxFilename.TabIndex = 8;
            this.textBoxFilename.TextChanged += new System.EventHandler(this.textBoxFilename_TextChanged);
            // 
            // labelFileExtension
            // 
            this.labelFileExtension.AutoSize = true;
            this.labelFileExtension.Location = new System.Drawing.Point(34, 144);
            this.labelFileExtension.Name = "labelFileExtension";
            this.labelFileExtension.Size = new System.Drawing.Size(108, 20);
            this.labelFileExtension.TabIndex = 10;
            this.labelFileExtension.Text = "File Extension";
            // 
            // comboBoxFileExtension
            // 
            this.comboBoxFileExtension.FormattingEnabled = true;
            this.comboBoxFileExtension.Location = new System.Drawing.Point(174, 136);
            this.comboBoxFileExtension.Name = "comboBoxFileExtension";
            this.comboBoxFileExtension.Size = new System.Drawing.Size(155, 28);
            this.comboBoxFileExtension.TabIndex = 11;
            // 
            // AsciiDocExportDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(779, 294);
            this.Controls.Add(this.comboBoxFileExtension);
            this.Controls.Add(this.labelFileExtension);
            this.Controls.Add(this.textBoxFilename);
            this.Controls.Add(this.labelFileName);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonExport);
            this.Controls.Add(this.buttonExpDir);
            this.Controls.Add(this.textBoxExpDir);
            this.Controls.Add(this.labelExpDir);
            this.Name = "AsciiDocExportDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AsciiDocExportDialog";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelExpDir;
        private System.Windows.Forms.TextBox textBoxExpDir;
        private System.Windows.Forms.Button buttonExpDir;
        private System.Windows.Forms.Button buttonExport;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label labelFileName;
        private System.Windows.Forms.TextBox textBoxFilename;
        private System.Windows.Forms.Label labelFileExtension;
        private System.Windows.Forms.ComboBox comboBoxFileExtension;
    }
}