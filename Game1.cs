using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Drawing;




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


        


        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;


        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            graphics.IsFullScreen = false;
            graphics.PreferredBackBufferWidth = 800;
            graphics.PreferredBackBufferHeight = 1200;


            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            enemyList = new List<Enemy>();
            enemyPos = new Vector2(0, 0);
            enemyTex = Content.Load<Texture2D>("ball");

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

     

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here


            foreach (Enemy enemy in enemyList)
            {
                enemy.Update();
            }



            base.Update(gameTime);

        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Microsoft.Xna.Framework.Color.CornflowerBlue);

            // TODO: Add your drawing code here
            spriteBatch.Begin();
            foreach (Enemy enemy in enemyList)
            {
                enemy.Draw(spriteBatch);
            }
            spriteBatch.End();


            base.Draw(gameTime);


        }
    }
}
