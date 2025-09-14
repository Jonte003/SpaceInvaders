using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;



namespace SpaceInvaders
{
    public class Enemy
    {
        public Texture2D tex;
        public Vector2 pos;

        public Enemy(Vector2 pos, Texture2D tex)
        {
            this.pos = pos;
            this.tex = tex;
        }
        public void Update()
        {
            pos.Y = pos.Y + 1;
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(tex, pos, Color.Red);
        }
    }
}
