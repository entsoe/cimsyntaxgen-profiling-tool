using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

/*************************************************************************\
***************************************************************************
* Product CimSyntaxGen      Company :Zamiren (Joinville-le-Pont France) *
*                                      Entsoe (Bruxelles Belgique)        *
***************************************************************************
***************************************************************************                     
* Version : 2.3.7                                         *    march 2019 * 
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
namespace CimSyntaxGen
{
    public partial class ExpiredForm : Form
    {
        public ExpiredForm()
        {
            InitializeComponent();
            this.Text = "Thank you for trying CimSyntaxGen";
            ConstantDefinition CD = new ConstantDefinition();
            TBExpired.Text = CD.GetExpirationWarning();
            LabExpirationDate.Text = LabExpirationDate.Text + " " +  CD.GetExpirationDate();
        }

        private void ButClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
