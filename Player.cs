using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;



namespace SpaceInvaders
{
    public class Player
    {
        public Texture2D tex;
        public Vector2 pos;
        public int windowWidth;
        public Player(Texture2D tex, Vector2 pos, int windowWidth)
        {
            this.tex = tex;
            this.pos = pos;
            this.windowWidth = windowWidth;


        }
        public void Update()
        {

            if (Keyboard.GetState().IsKeyDown(Keys.Left) && pos.X > 10)
            {
                pos.X = pos.X - 3;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Right) && pos.X < windowWidth - 10 - tex.Width)
            {
                pos.X = pos.X + 3;
            }





        }
        public void Draw(SpriteBatch spriteBatch)
        {

            spriteBatch.Draw(tex, pos, Color.White);
        }
    }

}
