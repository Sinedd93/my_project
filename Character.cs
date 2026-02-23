using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mortal_Kombat
{
    public class Character
    {
        #region Adattagok
        private Image player;
        private Image forwards;
        private Image backwards;
        private Image combo1;
        private Image block;
        private Image beinghit;
        private Image currentAnimation;
        private int playerX;
        private int playerY;
        private int endframe;
        private int totalframe;
        private int actionstrength;
        private float num;
        private bool gameplay;
        private bool left;
        private bool right;
        private bool directionpressed;
        private bool blockpressed;
        private Background background;
        //private EnemyCharacter enemy;
        private bool playerbeinghit;
        private int hitTimer;
        #endregion

        #region Konstruktor
        public Character(Background background)
        {
            this.Background = background;
            player = Image.FromFile("standing.gif");
            forwards = Image.FromFile("forwards.gif");
            backwards = Image.FromFile("backwards.gif");
            combo1 = Image.FromFile("combo1.gif");
            block = Image.FromFile("blocking1.gif");
            beinghit = Image.FromFile("liubeinghit.gif");

            playerX = 300;
            playerY = 300;

            SetUpAnimation();
            
        }
        #endregion

        #region Alprogramok
        public void SetUpAnimation()
        {
            ImageAnimator.Animate(player, OnFrameChackedHandeler);
            FrameDimension dimension = new FrameDimension(player.FrameDimensionsList[0]);
            totalframe = player.GetFrameCount(dimension);
            endframe = totalframe - 1;
        }
        private void OnFrameChackedHandeler(object sender,EventArgs e)
        {
            
        }
        
        public void Update(EnemyCharacter enemy, int worldwidth)
        {
            if (playerbeinghit)
            {
                playerX -= 3;
                hitTimer--;

                if(hitTimer <= 0)
                {
                    playerbeinghit = false;
                    ChangeAnimation(player);
                }
            }


            if (blockpressed) return;

            if (Left)
                playerX -= 6;

            if (Right)
                playerX += 6;

           
            if (playerX < 0)
                playerX = 0;

            if (playerX + player.Width > worldwidth)
                playerX = worldwidth - player.Width;

            UpdateCamera(worldwidth);
        }
        private void UpdateCamera(int worldWidth)
        {
            int screenWidth = 800; 

            int cameraX = playerX - screenWidth / 2;

            if (cameraX < 0)
                cameraX = 0;

            if (cameraX > worldWidth - screenWidth)
                cameraX = worldWidth - screenWidth;

            Background.Backgroundposition = -cameraX;
        }
        private void ChangeAnimation(Image newAnimation)
        {
            if (currentAnimation == newAnimation)
                return;

            currentAnimation = newAnimation;
            player = currentAnimation;

            SetUpAnimation();
        }
        public void PlayerMove(string direction)
        {
            if(direction == "left")
            {
                left = true;
                ChangeAnimation(backwards);
            }
            if(direction == "right")
            {
                right = true;
                ChangeAnimation(forwards);
            }

            directionpressed = true;
        }
        public void PlayerAttack(int strenght)
        {
            actionstrength = strenght;
            gameplay = true;

            ChangeAnimation(combo1);
        }
        public void PlayerBlock()
        {
            Blockpressed = true;
            ChangeAnimation(block);
        }
        private bool Collisions(int object1X, int object1Y,int object1Width,int object1Height,int object2X,int object2Y,int object2Width,int object2Height)
        {
            if (object1X + object1Width <= object2X || object1X >= object2X + object2Width || object1Y + object1Height <= object2Y || object1Y >= object2Y + object2Height)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public void CheckPunchHit(EnemyCharacter enemy)
        {
            bool collision = Collisions(playerX, playerY, player.Width, player.Height, enemy.EnemyX,enemy.EnemyY,enemy.Enemy.Width,enemy.Enemy.Height);
            if (collision && gameplay && num > 3 && num < 6)
            {
                enemy.TakeHit(actionstrength);
            }
        }
        public void LiuTakeHit(int damage)
        {
            if (blockpressed)
            {
                playerbeinghit = false;
                damage /= 2;

                hitTimer = 5;
                return;
            }

            playerbeinghit = true;
            hitTimer = 10;

            ChangeAnimation(beinghit);
        }
        public void ResetPlayer()
        {
            gameplay = false;
            Directionpressed = false;
            left = false;
            Right = false;
            blockpressed = false;
            num = 0;

            player = Image.FromFile("standing.gif");
            ChangeAnimation(player);
        }
        public void FrameInvastigate(EnemyCharacter enemy)
        {
            if (Gameplay)
            {
                if(num < totalframe)
                {
                    num += 0.5f;
                }
            }

            if(num == totalframe)
            {
                ResetPlayer();
            }

            
        }
        #endregion

        #region Tulajdonságok
        public Image Player { get => player; set => player = value; }
        public int PlayerX { get => playerX; set => playerX = value; }
        public int PlayerY { get => playerY; set => playerY = value; }
        public bool Gameplay { get => gameplay; set => gameplay = value; }
        public bool Directionpressed { get => directionpressed; set => directionpressed = value; }
        public bool Left { get => left; set => left = value; }
        public bool Right { get => right; set => right = value; }
        public Background Background { get => background; set => background = value; }
        public bool Blockpressed { get => blockpressed; set => blockpressed = value; }
        #endregion
    }
}
