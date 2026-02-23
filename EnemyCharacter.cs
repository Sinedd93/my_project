using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace Mortal_Kombat
{
    public class EnemyCharacter
    {
        #region Adattagok
        private Image enemy;
        private Image currentAnimation;

        private Image standing;
        private Image forwards;
        private Image backwards;
        private Image punch1;
        private Image beinghit;

        private int enemyX;
        private int enemyY;

        private int totalFrame;
        private int endFrame;

        private Character character;
        private Background background;

        private bool isBeingHit;
        private int hitTimer;

        private bool isAttacking;
        private float attackFrame;
        private int attackCooldown;
        #endregion

        #region Konstruktor
        public EnemyCharacter(Character character, Background background)
        {
            this.character = character;
            this.background = background;

            
            standing = Image.FromFile("EnemyStanding.gif");
            forwards = Image.FromFile("SSforwards.gif");
            backwards = Image.FromFile("SSbackwards.gif");
            Beinghit = Image.FromFile("beinghit.gif");
            punch1 = Image.FromFile("punch1.gif");

           
            currentAnimation = standing;
            enemy = currentAnimation;

            EnemyX = 420;
            EnemyY = 305;

            SetUpEnemyAnimation();
        }
        #endregion

        #region Animáció kezelés
        private void SetUpEnemyAnimation()
        {
            ImageAnimator.Animate(enemy, OnFrameChangedHandler);

            FrameDimension dimension =
                new FrameDimension(enemy.FrameDimensionsList[0]);

            totalFrame = enemy.GetFrameCount(dimension);
            endFrame = totalFrame - 1;
        }

        private void OnFrameChangedHandler(object sender, EventArgs e)
        {
        }

        private void ChangeAnimation(Image newAnimation)
        {
            if (currentAnimation == newAnimation)
                return;

            currentAnimation = newAnimation;
            enemy = currentAnimation;

            SetUpEnemyAnimation();
        }
        #endregion

        #region Mozgás
        public void EnemyMove(Character player, int worldWidth)
        {

            if (attackCooldown > 0)
            {
                attackCooldown--;
            }


            if (isBeingHit)
            {
                EnemyX += 3;
                hitTimer--;

                if (hitTimer <= 0)
                {
                    isBeingHit = false;
                    ChangeAnimation(standing);
                }

                return;
            }

            if (isAttacking)
            {
                attackFrame += 0.5f;

                if (attackFrame > totalFrame)
                {
                    isAttacking = false;
                    ChangeAnimation(standing);
                }

                return;
            }

            int distance = player.PlayerX - EnemyX;

           
            if (Math.Abs(distance) < 80 && attackCooldown == 0)
            {
                StartAttack();
                attackCooldown = 60; 
                return;
            }

            
            if (distance > 0)
            {
                EnemyX += 2;
                ChangeAnimation(backwards);
            }
            else
            {
                EnemyX -= 2;
                ChangeAnimation(forwards);
            }

            
            if (EnemyX < 0)
                EnemyX = 0;

            if (EnemyX + enemy.Width > worldWidth)
                EnemyX = worldWidth - enemy.Width;
        }
        public void TakeHit(int damage)
        {
            isBeingHit = true;
            hitTimer = 10; 

            ChangeAnimation(beinghit);
        }
        public void StartAttack()
        {
            if (isBeingHit) return;

            isAttacking = true;
            attackFrame = 0;

            ChangeAnimation(punch1);
        }
        public void CheckAttackHit(Character player)
        {
            if (!isAttacking) return;

            
            if (attackFrame < 3 || attackFrame > 6) return;

            Rectangle enemyRect = new Rectangle(
                EnemyX,
                EnemyY,
                enemy.Width,
                enemy.Height);

            Rectangle playerRect = new Rectangle(
                player.PlayerX,
                player.PlayerY,
                player.Player.Width,
                player.Player.Height);

            if (enemyRect.IntersectsWith(playerRect))
            {
                player.LiuTakeHit(10);
            }
        }
        #endregion

        #region Tulajdonságok
        public Image Enemy => enemy;
       
        public Image Beinghit { get => beinghit; set => beinghit = value; }
        public int EnemyX { get => enemyX; set => enemyX = value; }
        public int EnemyY { get => enemyY; set => enemyY = value; }
        #endregion
    }
}
