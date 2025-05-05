using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CimSyntaxGen.Option
{
    public partial class DialStereosExport : Form
    {
        
        public ListBox dialbox
        {
            get
            {
                return this.listBox1;
            }
            set
            {

            }
        }
        List<string> _selectedStereotypes=new List<string>();
        List<string> stereotypes = new List<string>();
        public List<string> selectedStereotypes
        {
            get
            {
                return this._selectedStereotypes;
            }
            set
            {
                stereotypes = value;
            }
        }
        public DialStereosExport(XMLProfileParameters profparams)
        {
            InitializeComponent();
            listBox1.BorderStyle = BorderStyle.FixedSingle;
           

           // this.ResumeLayout(true);
          //  listBox1.Show();
        }

        private void Listbox1_SelectedIndexChange(object sender, EventArgs e)
        {
            for (int i = 0; i < this.listBox1.Items.Count; i++)
            {
                if (this.listBox1.GetSelected(i))
                {
                    MessageBox.Show(" ligne selectionnee " + listBox1.Items[i].ToString());
                    break;
                }
            }
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ListBox.SelectedIndexCollection ls = dialbox.SelectedIndices;
            string ff="";
            _selectedStereotypes = new List<string>();
            for(int i=0;i<ls.Count;i++)
            {
               // ff = ff + " | " + ls[i].ToString();

               // _selectedStereotypes.Add(ls[i].ToString());
                int index = (int)ls[i];
                _selectedStereotypes.Add(stereotypes[index]);
            }
            _selectedStereotypes.Add("all"); // adding conventionaly the stereotype all which means all stereotypes
            for (int i = 0; i < _selectedStereotypes.Count; i++)
            {
                RDFLAutilitaires.reportlog.WriteLine(" entsoe stereotypes export selected index={0}, stereotype={1} ", i.ToString(), _selectedStereotypes[i]);
            }
                // MessageBox.Show(" indexes " + ff);
                this.Close();
        }



        public int stereotptypes { get; set; }
    }
}
