using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace GameAiExample
{
    public sealed class AiGame : Game
    {
        private readonly GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch = null!;
        private Texture2D pixel = null!;
        private readonly Player player = new(new Vector2(100, 260));
        private readonly Enemy enemy = new(new Vector2(760, 120));
        private readonly World world = new();
        public AiGame()
        {
            graphics = new GraphicsDeviceManager(this)
            {
                PreferredBackBufferWidth = 900,
                PreferredBackBufferHeight = 520
            };
            IsMouseVisible = true;
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData([Color.White]);
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            player.Update(world, dt);



            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);
            spriteBatch.Begin();
            DrawRect(new Rectangle((int)player.Position.X - 12, (int)player.Position.Y - 12, 24, 24), Color.DodgerBlue);
            DrawRect(new Rectangle((int)enemy.Position.X - 14, (int)enemy.Position.Y - 14, 28, 28), Color.IndianRed);
            spriteBatch.End();
            base.Draw(gameTime);
        }

        private void DrawLine(Vector2 from, Vector2 to, Color color)
        {
            Vector2 delta = to - from;
            spriteBatch.Draw(pixel, from, null, color, MathF.Atan2(delta.Y, delta.X),
                Vector2.Zero, new Vector2(delta.Length(), 2f), SpriteEffects.None, 0f);
        }
        private void DrawRect(Rectangle rectangle, Color color) => spriteBatch.Draw(pixel, rectangle, color);
    }

    public sealed class Player(Vector2 position)
    {
        public Vector2 Position { get; private set; } = position;
        public Vector2 Velocity { get; private set; }

        public void Update(World world, float dt)
        {
            KeyboardState keyboard = Keyboard.GetState();
            Vector2 direction = Vector2.Zero;
            if (keyboard.IsKeyDown(Keys.Left) || keyboard.IsKeyDown(Keys.A)) direction.X--;
            if (keyboard.IsKeyDown(Keys.Right) || keyboard.IsKeyDown(Keys.D)) direction.X++;
            if (keyboard.IsKeyDown(Keys.Up) || keyboard.IsKeyDown(Keys.W)) direction.Y--;
            if (keyboard.IsKeyDown(Keys.Down) || keyboard.IsKeyDown(Keys.S)) direction.Y++;
            if (direction != Vector2.Zero) direction.Normalize();
            Velocity = direction * 180f;
            Vector2 next = Position + Velocity * dt;
            Position = Vector2.Clamp(next, new Vector2(16), new Vector2(884, 504));
        }
    }

    public sealed class Enemy(Vector2 position)
    {
        public Vector2 Position { get; set; } = position;
        public float Speed { get; set; } = 120f;
    }

    public sealed class World
    {
        
    }
}
