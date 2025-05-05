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
      
    public partial class Affiche : Form
    {
        //string Name = "";
       //public string Text = "";

        public Affiche()
        {
            InitializeComponent();


            /*************************************/
        }
        public Affiche(string name)
        {
            InitializeComponent();
            this.Name = name;
            this.Text = name;
            this.label1.Text = name;
            /*************************************/
        }
   public     void newtext(string text)
        {
            this.label1.Text = text;
        }

       

        public void setmax(int max)
        {
            // traitement de la barre
          //  MessageBox.Show(" progressbar setmax min=" + this.progressBar1.Minimum + ",value=" + this.progressBar1.Value + ",max=" + this.progressBar1.Maximum);
            this.CenterToScreen();
            this.BringToFront();
            // Display the ProgressBar control.
            this.progressBar1.Visible = true;
            // Set Minimum to 1 to represent the first file being copied.
            this.progressBar1.Minimum = 1;
            // Set Maximum to the total number of files to copy.
            this.progressBar1.Maximum = max;
            // Set the initial value of the ProgressBar.
            this.progressBar1.Value = 1;
            // Set the Step property to a value of 1 to represent each file being copied.
            this.progressBar1.Step = 1;
			
        }
        public void progress()
        {
          //  MessageBox.Show(" progressbar progress  min=" + this.progressBar1.Minimum + ",value=" + this.progressBar1.Value + ",max=" + this.progressBar1.Maximum);
            // Perform the increment on the ProgressBar.
            this.progressBar1.PerformStep();
        }
        public void scale()
        {
            //this.progressBar1.Scale();
        }
        public void invisible()
        {
            this.progressBar1.Visible = false;
        }
        public void resetmax(int max)
        {
            if (max == 0) max = 1; // pour empecher la value d'etre inferieure au max
          //  MessageBox.Show(" progressbar resetmax min=" + this.progressBar1.Minimum + ",value=" + this.progressBar1.Value + ",max=" + this.progressBar1.Maximum);
            this.progressBar1.Visible = true;
            // Set Minimum to 1 to represent the first file being copied.
            this.progressBar1.Minimum = 1;
            // Set Maximum to the total number of files to copy.
            this.progressBar1.Maximum = max;
            // Set the initial value of the ProgressBar.
            this.progressBar1.Value = 1;
            // Set the Step property to a value of 1 to represent each file being copied.
            this.progressBar1.Step = 1;
        }
            
      

    }
          
}
