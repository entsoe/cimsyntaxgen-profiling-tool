using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace CimSyntaxGen.Utilities
{
    partial class MsgBox
    {
        private static Thread msgThread;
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
            this.textLabel = new System.Windows.Forms.Label()
            {
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Left = 10
            };
            this.SuspendLayout();
            // 
            // textLabel
            // 
            this.textLabel.AutoEllipsis = true;
            this.textLabel.AutoSize = false;
            this.textLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textLabel.Location = new System.Drawing.Point(60, 33);
            this.textLabel.Name = "textLabel";
            this.textLabel.Size = new System.Drawing.Size(680, 25);
            this.textLabel.TabIndex = 0;
            this.textLabel.Text = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
            // 
            // MsgBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 148);
            this.Controls.Add(this.textLabel);
            this.Name = "MsgBox";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Note";
            this.TopMost = true;
            this.ControlBox = false;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label textLabel;

        public void SetText(string txt)
        {
            textLabel.Text = txt;
        }

        public void ShowDlg()
        {

            this.ShowDialog();
        }

        public void ShowBox(string text)
        {
            this.textLabel.Text = text;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(text.Length * 15, 100);
            msgThread = new Thread(ShowDlg);
            msgThread.Start();
        }

        public void ShowLoading()
        {
            string text = "Loading...";
            this.textLabel.Text = text;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(text.Length * 15, 100);
            msgThread = new Thread(ShowDlg);
            msgThread.Start();
        }

        public void ShowProcessing()
        {
            string text = "Processing...";
            this.textLabel.Text = text;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(text.Length * 15, 100);
            msgThread = new Thread(ShowDlg);
            msgThread.Start();
        }

        public void CloseBox()
        {
            this.Dispose();
            if(msgThread != null) msgThread.Abort();
        }

    }
}