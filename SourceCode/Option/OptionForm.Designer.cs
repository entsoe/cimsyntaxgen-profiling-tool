namespace CimSyntaxGen.Option
{
    partial class OptionForm
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.GBDataProfile = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.CBLog = new System.Windows.Forms.CheckBox();
            this.ButNew = new System.Windows.Forms.Button();
            this.ButSave = new System.Windows.Forms.Button();
            this.Butdelete = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.CBCC = new System.Windows.Forms.CheckBox();
            this.CBXref = new System.Windows.Forms.CheckBox();
            this.CBModeBatch = new System.Windows.Forms.CheckBox();
            this.CBSNS = new System.Windows.Forms.CheckBox();
            this.CBXmlbase = new System.Windows.Forms.CheckBox();
            this.newtextbox = new System.Windows.Forms.TextBox();
            this.cancelBtn = new System.Windows.Forms.Button();
            this.checkBoxLog = new System.Windows.Forms.CheckBox();
            this.textBoxLogFile = new System.Windows.Forms.TextBox();
            this.labelLogFile = new System.Windows.Forms.Label();
            this.buttonLogFileDir = new System.Windows.Forms.Button();
            this.GBDataProfile.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // GBDataProfile
            // 
            this.GBDataProfile.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.GBDataProfile.Controls.Add(this.label3);
            this.GBDataProfile.Controls.Add(this.label1);
            this.GBDataProfile.Controls.Add(this.label2);
            this.GBDataProfile.Location = new System.Drawing.Point(19, 118);
            this.GBDataProfile.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.GBDataProfile.Name = "GBDataProfile";
            this.GBDataProfile.Padding = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.GBDataProfile.Size = new System.Drawing.Size(853, 415);
            this.GBDataProfile.TabIndex = 4;
            this.GBDataProfile.TabStop = false;
            this.GBDataProfile.Text = "DataProfile";
            this.GBDataProfile.Enter += new System.EventHandler(this.GBAddinSettings_Enter);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(672, 0);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 25);
            this.label3.TabIndex = 11;
            this.label3.Text = "RDFS";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(205, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 25);
            this.label1.TabIndex = 9;
            this.label1.Text = "Stereotype";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(455, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 25);
            this.label2.TabIndex = 10;
            this.label2.Text = "HtmlDoc";
            // 
            // CBLog
            // 
            this.CBLog.AutoSize = true;
            this.CBLog.Location = new System.Drawing.Point(12, 38);
            this.CBLog.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.CBLog.Name = "CBLog";
            this.CBLog.Size = new System.Drawing.Size(80, 29);
            this.CBLog.TabIndex = 5;
            this.CBLog.Text = "Log";
            this.CBLog.UseVisualStyleBackColor = true;
            this.CBLog.Click += new System.EventHandler(this.CBLog_Click);
            // 
            // ButNew
            // 
            this.ButNew.Location = new System.Drawing.Point(29, 545);
            this.ButNew.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.ButNew.Name = "ButNew";
            this.ButNew.Size = new System.Drawing.Size(200, 38);
            this.ButNew.TabIndex = 7;
            this.ButNew.Text = "new";
            this.ButNew.UseVisualStyleBackColor = true;
            this.ButNew.Click += new System.EventHandler(this.ButNew_Click);
            // 
            // ButSave
            // 
            this.ButSave.Location = new System.Drawing.Point(29, 708);
            this.ButSave.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.ButSave.Name = "ButSave";
            this.ButSave.Size = new System.Drawing.Size(149, 54);
            this.ButSave.TabIndex = 5;
            this.ButSave.Text = "Save";
            this.ButSave.UseVisualStyleBackColor = true;
            this.ButSave.Click += new System.EventHandler(this.ButSave_Click);
            // 
            // Butdelete
            // 
            this.Butdelete.Location = new System.Drawing.Point(623, 545);
            this.Butdelete.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.Butdelete.Name = "Butdelete";
            this.Butdelete.Size = new System.Drawing.Size(200, 38);
            this.Butdelete.TabIndex = 8;
            this.Butdelete.Text = "delete";
            this.Butdelete.UseVisualStyleBackColor = true;
            this.Butdelete.Click += new System.EventHandler(this.ButDelete_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.CBCC);
            this.groupBox2.Controls.Add(this.CBXref);
            this.groupBox2.Controls.Add(this.CBModeBatch);
            this.groupBox2.Controls.Add(this.CBSNS);
            this.groupBox2.Controls.Add(this.CBXmlbase);
            this.groupBox2.Controls.Add(this.CBLog);
            this.groupBox2.Location = new System.Drawing.Point(24, 24);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.groupBox2.Size = new System.Drawing.Size(1105, 82);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "AppSettings";
            // 
            // CBCC
            // 
            this.CBCC.AutoSize = true;
            this.CBCC.Location = new System.Drawing.Point(860, 35);
            this.CBCC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.CBCC.Name = "CBCC";
            this.CBCC.Size = new System.Drawing.Size(205, 29);
            this.CBCC.TabIndex = 10;
            this.CBCC.Text = "CodeComponent";
            this.CBCC.UseVisualStyleBackColor = true;
            this.CBCC.Click += new System.EventHandler(this.CBCC_Click);
            // 
            // CBXref
            // 
            this.CBXref.AutoSize = true;
            this.CBXref.Location = new System.Drawing.Point(671, 36);
            this.CBXref.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.CBXref.Name = "CBXref";
            this.CBXref.Size = new System.Drawing.Size(188, 29);
            this.CBXref.TabIndex = 9;
            this.CBXref.Text = "SawsdlNoPack";
            this.CBXref.UseVisualStyleBackColor = true;
            this.CBXref.CheckedChanged += new System.EventHandler(this.CBXSDByRef_CheckedChanged);
            // 
            // CBModeBatch
            // 
            this.CBModeBatch.AutoSize = true;
            this.CBModeBatch.Location = new System.Drawing.Point(524, 38);
            this.CBModeBatch.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.CBModeBatch.Name = "CBModeBatch";
            this.CBModeBatch.Size = new System.Drawing.Size(153, 29);
            this.CBModeBatch.TabIndex = 8;
            this.CBModeBatch.Text = "ModeBatch";
            this.CBModeBatch.UseVisualStyleBackColor = true;
            this.CBModeBatch.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged_2);
            // 
            // CBSNS
            // 
            this.CBSNS.AutoSize = true;
            this.CBSNS.Location = new System.Drawing.Point(229, 38);
            this.CBSNS.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.CBSNS.Name = "CBSNS";
            this.CBSNS.Size = new System.Drawing.Size(276, 29);
            this.CBSNS.TabIndex = 7;
            this.CBSNS.Text = "StereotypeNameSpaces";
            this.CBSNS.UseVisualStyleBackColor = true;
            this.CBSNS.Click += new System.EventHandler(this.CBSNS_Click);
            // 
            // CBXmlbase
            // 
            this.CBXmlbase.AutoSize = true;
            this.CBXmlbase.Location = new System.Drawing.Point(112, 38);
            this.CBXmlbase.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.CBXmlbase.Name = "CBXmlbase";
            this.CBXmlbase.Size = new System.Drawing.Size(127, 29);
            this.CBXmlbase.TabIndex = 6;
            this.CBXmlbase.Text = "Xmlbase";
            this.CBXmlbase.UseVisualStyleBackColor = true;
            this.CBXmlbase.Click += new System.EventHandler(this.CBXmlbase_Click);
            // 
            // newtextbox
            // 
            this.newtextbox.Location = new System.Drawing.Point(244, 545);
            this.newtextbox.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.newtextbox.Name = "newtextbox";
            this.newtextbox.Size = new System.Drawing.Size(288, 31);
            this.newtextbox.TabIndex = 10;
            // 
            // cancelBtn
            // 
            this.cancelBtn.Location = new System.Drawing.Point(940, 708);
            this.cancelBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(149, 54);
            this.cancelBtn.TabIndex = 11;
            this.cancelBtn.Text = "Cancel";
            this.cancelBtn.UseVisualStyleBackColor = true;
            this.cancelBtn.Click += new System.EventHandler(this.cancelBtn_Click);
            // 
            // checkBoxLog
            // 
            this.checkBoxLog.AutoSize = true;
            this.checkBoxLog.Location = new System.Drawing.Point(36, 634);
            this.checkBoxLog.Name = "checkBoxLog";
            this.checkBoxLog.Size = new System.Drawing.Size(189, 29);
            this.checkBoxLog.TabIndex = 13;
            this.checkBoxLog.Text = "Logging On/Off";
            this.checkBoxLog.UseVisualStyleBackColor = true;
            this.checkBoxLog.CheckedChanged += new System.EventHandler(this.checkBoxLog_CheckedChanged);
            // 
            // textBoxLogFile
            // 
            this.textBoxLogFile.Location = new System.Drawing.Point(479, 634);
            this.textBoxLogFile.Name = "textBoxLogFile";
            this.textBoxLogFile.Size = new System.Drawing.Size(512, 31);
            this.textBoxLogFile.TabIndex = 14;
            // 
            // labelLogFile
            // 
            this.labelLogFile.AutoSize = true;
            this.labelLogFile.Location = new System.Drawing.Point(275, 635);
            this.labelLogFile.Name = "labelLogFile";
            this.labelLogFile.Size = new System.Drawing.Size(181, 25);
            this.labelLogFile.TabIndex = 15;
            this.labelLogFile.Text = "Log File Directory";
            // 
            // buttonLogFileDir
            // 
            this.buttonLogFileDir.Location = new System.Drawing.Point(1014, 622);
            this.buttonLogFileDir.Name = "buttonLogFileDir";
            this.buttonLogFileDir.Size = new System.Drawing.Size(75, 54);
            this.buttonLogFileDir.TabIndex = 16;
            this.buttonLogFileDir.Text = ". . .";
            this.buttonLogFileDir.UseVisualStyleBackColor = true;
            this.buttonLogFileDir.Click += new System.EventHandler(this.buttonLogFileDir_Click);
            // 
            // OptionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1163, 792);
            this.Controls.Add(this.buttonLogFileDir);
            this.Controls.Add(this.labelLogFile);
            this.Controls.Add(this.textBoxLogFile);
            this.Controls.Add(this.checkBoxLog);
            this.Controls.Add(this.cancelBtn);
            this.Controls.Add(this.newtextbox);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.Butdelete);
            this.Controls.Add(this.ButSave);
            this.Controls.Add(this.GBDataProfile);
            this.Controls.Add(this.ButNew);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.Name = "OptionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Option";
            this.Load += new System.EventHandler(this.OptionForm_Load);
            this.GBDataProfile.ResumeLayout(false);
            this.GBDataProfile.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox GBDataProfile;
        private System.Windows.Forms.CheckBox CBLog;
        private System.Windows.Forms.Button ButSave;
        private System.Windows.Forms.Button ButNew;
        private System.Windows.Forms.Button Butdelete;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox CBSNS;
        private System.Windows.Forms.CheckBox CBXmlbase;
        private System.Windows.Forms.TextBox newtextbox;
        private System.Windows.Forms.CheckBox CBModeBatch;
        private System.Windows.Forms.CheckBox CBXref;
        private System.Windows.Forms.CheckBox CBCC;
        private System.Windows.Forms.Button cancelBtn;
        private System.Windows.Forms.CheckBox checkBoxLog;
        private System.Windows.Forms.TextBox textBoxLogFile;
        private System.Windows.Forms.Label labelLogFile;
        private System.Windows.Forms.Button buttonLogFileDir;
    }
}