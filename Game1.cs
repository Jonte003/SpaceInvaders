using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;






namespace SpaceInvaders
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        public Vector2 enemyPos;
        public Texture2D enemyTex;
        public Enemy enemy;
        public List<Enemy> enemyList;

        public Vector2 playerPos;
        public Player player;
        public Texture2D playerTex;

        public Texture2D bulletTex;
        public Vector2 bulletPos;
        public Bullet bullet;
        public List<Bullet> bulletList;

        public int windowWidth;
        public int windowHeight;


        


        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;


        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here



            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            windowWidth = Window.ClientBounds.Width;
            windowHeight = Window.ClientBounds.Height;

            enemyList = new List<Enemy>();
            enemyPos = new Vector2(0, 0);
            enemyTex = Content.Load<Texture2D>("ball");

            playerTex = Content.Load<Texture2D>("ball");
            playerPos = new Vector2(windowWidth / 2 - playerTex.Width, windowHeight - 30 - playerTex.Height); //Centrerar Player 30 px från nedre kant

            bulletTex = Content.Load<Texture2D>("ball");
            bulletPos = new Vector2(0, 0);
            bulletList = new List<Bullet>();

            for (int Y = 0; Y < 3; Y++)
            {
                enemyPos.Y = 70 * Y;
                for (int X = 0; X < 5; X++)
                {
                    enemyPos.X = 70 * X;
                    enemy = new Enemy(enemyPos, enemyTex);
                    enemyList.Add(enemy);

                }
            }

            player = new Player(playerTex, playerPos, windowWidth);



     

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here



            if (Keyboard.GetState().IsKeyDown(Keys.Space))
            {
                bulletPos = player.pos;
                bullet = new Bullet(player.pos, bulletTex);
                bulletList.Add(bullet);
            }
            foreach (Enemy enemy in enemyList)
            {
                enemy.Update();
            }
            foreach (Bullet bullet in bulletList)
            {
                bullet.Update();
            }


            base.Update(gameTime);      

            player.Update();




                



            base.Update(gameTime);

        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Microsoft.Xna.Framework.Color.DarkGray);

            // TODO: Add your drawing code here
            spriteBatch.Begin();
            foreach (Enemy enemy in enemyList)
            {
                enemy.Draw(spriteBatch);
            }
            foreach (Bullet bullet in bulletList)
            {
                bullet.Draw(spriteBatch);
            }
            player.Draw(spriteBatch);



            spriteBatch.End();



            base.Draw(gameTime);


        }
    }
}
// System.Diagnotics.Debug.Writeline("")
// Rectangle rec1 = new Rectangle(x,x,x,x)
// if (rect.Intersects((rec2))