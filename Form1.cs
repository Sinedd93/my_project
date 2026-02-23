using AxWMPLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mortal_Kombat
{
    public partial class Form1 : Form
    {

        #region Konstruktor
        public Form1()
        {
            InitializeComponent();
            
        }
        #endregion

        #region Alprogramok
        private void bt_start_Click(object sender, EventArgs e)
        {
            axWMPMenu.Ctlcontrols.stop();

            GameForm frm = new GameForm();
            frm.Show();


        }
        private void Form1_Load_1(object sender, EventArgs e)
        {
            axWMPMenu.URL = "mk3-01000.mp3";
            axWMPMenu.settings.setMode("loop", true);
            axWMPMenu.settings.volume = 50;
            axWMPMenu.Ctlcontrols.play();
        }
        #endregion


    }
}
