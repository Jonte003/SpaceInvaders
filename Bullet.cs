using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using static System.Net.Mime.MediaTypeNames;

namespace SpaceInvaders
{
    public class Bullet
    {
        public Texture2D tex;
        public Vector2 pos;
        public Bullet(Vector2 pos, Texture2D tex)
        {
            this.tex = tex;
            this.pos = pos;
        }
        public void Update()
        {
            pos.Y = pos.Y - 5;
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(tex, pos, Color.Blue);
        }
    }
}
