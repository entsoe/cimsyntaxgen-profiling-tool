namespace CimSyntaxGen
{
    partial class DialFile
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.button2 = new System.Windows.Forms.Button();
            this.CBNavigable = new System.Windows.Forms.CheckBox();
            this.CB61968 = new System.Windows.Forms.CheckBox();
            this.CB62325 = new System.Windows.Forms.CheckBox();
            this.CB61970 = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(77, 34);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(199, 22);
            this.textBox1.TabIndex = 0;
            this.textBox1.Enter += new System.EventHandler(this.textbox1_enter);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(291, 31);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(48, 28);
            this.button1.TabIndex = 1;
            this.button1.Text = "...";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.InitialDirectory = ".";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(186, 202);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 28);
            this.button2.TabIndex = 2;
            this.button2.Text = "OK";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_click);
            // 
            // CBNavigable
            // 
            this.CBNavigable.AutoSize = true;
            this.CBNavigable.Location = new System.Drawing.Point(77, 142);
            this.CBNavigable.Name = "CBNavigable";
            this.CBNavigable.Size = new System.Drawing.Size(145, 21);
            this.CBNavigable.TabIndex = 3;
            this.CBNavigable.Text = "NavigableEnabled";
            this.CBNavigable.UseVisualStyleBackColor = true;
            this.CBNavigable.CheckStateChanged += new System.EventHandler(this.CBNavigable_changed);
            // 
            // CB61968
            // 
            this.CB61968.AutoSize = true;
            this.CB61968.Location = new System.Drawing.Point(77, 90);
            this.CB61968.Name = "CB61968";
            this.CB61968.Size = new System.Drawing.Size(144, 21);
            this.CB61968.TabIndex = 4;
            this.CB61968.Text = "isBased on 61968";
            this.CB61968.UseVisualStyleBackColor = true;
            this.CB61968.CheckedChanged += new System.EventHandler(this.CB61968_changed);
            // 
            // CB62325
            // 
            this.CB62325.AutoSize = true;
            this.CB62325.Location = new System.Drawing.Point(77, 115);
            this.CB62325.Name = "CB62325";
            this.CB62325.Size = new System.Drawing.Size(144, 21);
            this.CB62325.TabIndex = 5;
            this.CB62325.Text = "isBased on 62325";
            this.CB62325.UseVisualStyleBackColor = true;
            this.CB62325.CheckStateChanged += new System.EventHandler(this.CB62325_changed);
            // 
            // CB61970
            // 
            this.CB61970.AutoSize = true;
            this.CB61970.Location = new System.Drawing.Point(77, 63);
            this.CB61970.Name = "CB61970";
            this.CB61970.Size = new System.Drawing.Size(165, 21);
            this.CB61970.TabIndex = 6;
            this.CB61970.Text = "isBased on IEC61970";
            this.CB61970.UseVisualStyleBackColor = true;
            this.CB61970.CheckedChanged += new System.EventHandler(this.CB61970_CheckedChanged);
            // 
            // DialFile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(379, 322);
            this.Controls.Add(this.CB61970);
            this.Controls.Add(this.CB62325);
            this.Controls.Add(this.CB61968);
            this.Controls.Add(this.CBNavigable);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "DialFile";
            this.Text = "Choose file";
            this.Load += new System.EventHandler(this.DialFile_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.CheckBox CBNavigable;
        private System.Windows.Forms.CheckBox CB61968;
        private System.Windows.Forms.CheckBox CB62325;
        private System.Windows.Forms.CheckBox CB61970;
    }
}