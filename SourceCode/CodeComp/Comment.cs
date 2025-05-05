using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
/*************************************************************************\
***************************************************************************
* Product CimSyntaxGen      Company : Zamiren (Joinville-le-Pont France)  *
*                                      Entsoe (Bruxelles Belgique)        *
***************************************************************************
***************************************************************************                     
* Version : 2.4.1                                      *    decembre 2019 * 
*                                                                         *
***************************************************************************
*                                                                         *
*       Credit to:                                                        *
*                   Andre Maizener   andre.maizener@zamiren.fr            *
*                   Jean-Luc Sanson  jean-luc.sanson@noos.fr              *
*                                                                         *
*                                                                         *
*      Contact: +33148854006                                              *
*                                                                         *
***************************************************************************

**************************************************************************/

namespace CimSyntaxGen.CodeComp
{
    public partial class Comment : Form
    {

        codecomponentForm ccform;
        public string fichier
        {
            get
            {
                return this.label2.Text;
            }
            set
            {
                this.label2.Text = value;
            }
        }
        public Comment(codecomponentForm ccform)
        {
            InitializeComponent();
            this.ccform = ccform;
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.textBox2.Text = "";
            this.ccform.commentaire = "";
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.ccform.commentaire = this.textBox2.Text;
            this.Close();
        }

        private void Comment_Load(object sender, EventArgs e)
        {

        }
    }
}
