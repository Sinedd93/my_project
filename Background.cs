using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mortal_Kombat
{
    public class Background
    {
        #region Adattagok
        private List<string> backgrounds;
        private Image backgroundImage;
        private int bgpieces;
        private int backgroundposition;
        #endregion

        #region Konstruktor
        public Background()
        {
            backgrounds = new List<string>();
            backgroundImage = null;
            bgpieces = 0;
            backgroundposition = 0;
        }
        #endregion


        #region Tulajdonságok
        public List<string> Backgrounds { get => backgrounds; set => backgrounds = value; }
        public Image BackgroundImage { get => backgroundImage; set => backgroundImage = value; }
        public int Bgpieces { get => bgpieces; set => bgpieces = value; }
        public int Backgroundposition { get => backgroundposition; set => backgroundposition = value; }
        #endregion
    }
}
