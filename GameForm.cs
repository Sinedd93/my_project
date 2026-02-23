using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace Mortal_Kombat
{
    public partial class GameForm : Form
    {
        private enum GameState
        {
            IntroRound,
            IntroFight,
            Fighting
        }

        private GameState currentState;

        #region Adattagok
        private Background background;
        private Character character;
        private EnemyCharacter enemy;
        private const int WORLD_WIDTH = 800;
        private Timer timer = new Timer();
        private Stopwatch introWatch = new Stopwatch();
        #endregion

        #region Konstruktor
        public GameForm()
        {
            InitializeComponent();

            this.Shown += GameForm_Shown;
            background = new Background();
            character = new Character(background);
            enemy = new EnemyCharacter(character,background);
            timer.Interval = 16;
            timer.Tick += GameTimer;
            
            SetUp();
        }
        #endregion

        #region Alprogramok
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            int cameraOffset = background.Backgroundposition;

            
            g.DrawImage(background.BackgroundImage, cameraOffset, 0);

            
            g.DrawImage(character.Player,
                character.PlayerX + cameraOffset,
                character.PlayerY);

            
            g.DrawImage(enemy.Enemy,
                enemy.EnemyX + cameraOffset,
                enemy.EnemyY);

            if (currentState == GameState.IntroRound)
            {
                DrawCenteredText(g, "ROUND 1");
            }
            else if (currentState == GameState.IntroFight)
            {
                DrawCenteredText(g, "FIGHT!");
            }

            base.OnPaint(e);
        }
        private void DrawCenteredText(Graphics g, string text)
        {
            using (Font font = new Font("Arial", 40, FontStyle.Bold))
            using (Brush brush = new SolidBrush(Color.Red))
            {
                SizeF size = g.MeasureString(text, font);
                g.DrawString(text, font, brush,
                    (Width - size.Width) / 2,
                    120);
            }
        }
        private void SetUp()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            background.Backgrounds = Directory.GetFiles("background", "*.jpg").ToList();
            background.BackgroundImage = Image.FromFile(background.Backgrounds[background.Bgpieces]);
            character.Player = Image.FromFile("standing.gif");
           
            character.SetUpAnimation(); 
        }
       
        private void GameForm_Shown(object sender, EventArgs e)
        {
            currentState = GameState.IntroRound;

            axWMPMenu.URL = Path.Combine(Application.StartupPath, "round1.mp3");
            axWMPMenu.settings.setMode("loop", false);
            axWMPMenu.Ctlcontrols.play();

            introWatch.Restart();

            timer.Start();   
        }
        

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (character.Gameplay) return;

            if(e.KeyCode == Keys.Left && !character.Directionpressed && !character.Blockpressed)
            {
                character.PlayerMove("left");
            }
            else if(e.KeyCode == Keys.Right && !character.Directionpressed && !character.Blockpressed)
            {
                character.PlayerMove("right");
            }
            else if(e.KeyCode == Keys.S && !character.Directionpressed && !character.Gameplay)
            {
                character.PlayerAttack(10);
            }
            else if(e.KeyCode == Keys.Q && !character.Directionpressed && !character.Blockpressed)
            {
                character.PlayerBlock();

            }
        }

        private void GameForm_KeyUp(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Left && !character.Right && !character.Blockpressed)
            {
                character.Left = false;
                character.ResetPlayer();
            }
            else if(e.KeyCode == Keys.Right && !character.Left && !character.Blockpressed)
            {
                character.Right = false;
                character.ResetPlayer();
            }
            else if(e.KeyCode == Keys.Q && !character.Directionpressed)
            {
                character.ResetPlayer();
            }
        }
        private void GameTimer(object sender, EventArgs e)
        {
            Invalidate();
            ImageAnimator.UpdateFrames();

            if (currentState == GameState.IntroRound)
            {
                if (introWatch.ElapsedMilliseconds > 1500)
                {
                    currentState = GameState.IntroFight;

                    axWMPMenu.URL = Path.Combine(Application.StartupPath, "fight.mp3");
                    axWMPMenu.settings.setMode("loop", false);
                    axWMPMenu.Ctlcontrols.play();

                    introWatch.Restart();
                }
            }
            else if (currentState == GameState.IntroFight)
            {
                if (introWatch.ElapsedMilliseconds > 1000)
                {
                    currentState = GameState.Fighting;

                    axWMPMenu.URL = Path.Combine(Application.StartupPath, "fightmusic.mp3");
                    axWMPMenu.settings.setMode("loop", true);
                    axWMPMenu.Ctlcontrols.play();
                }
            }
            else if (currentState == GameState.Fighting)
            {
                character.Update(enemy, WORLD_WIDTH);
                enemy.EnemyMove(character, WORLD_WIDTH);
                character.CheckPunchHit(enemy);
                enemy.CheckAttackHit(character);
                character.FrameInvastigate(enemy);
            }

        }

        #endregion

       
    }
}
