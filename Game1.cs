using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MonoGame_Topic_4___Tracking_Time_and_Sound
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        SpriteFont bombFont;
        Texture2D bombTexture;
        Rectangle bombRect;
        SoundEffect explosion;
        SoundEffectInstance explosionInstance;

        Rectangle window;

        float seconds;
        bool exploded;

        Rectangle resetRect;

        MouseState mouseState;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            window = new Rectangle(0, 0, 800, 500);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
          //  this.Window.Title = mouseState.Position.ToString();

            bombRect = new Rectangle(50, 50, 700, 400);
            resetRect = new Rectangle(253, 132, 10, 17);

            exploded = false;
            seconds = 0;

            _graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            bombTexture = Content.Load<Texture2D>("bomb");
            bombFont = Content.Load<SpriteFont>("bombFont");
            explosion = Content.Load<SoundEffect>("explosion");
            explosionInstance = explosion.CreateInstance();

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            // this.Window.Title = mouseState.Position.ToString();

            seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;

            mouseState = Mouse.GetState();
            if (mouseState.LeftButton == ButtonState.Pressed && resetRect.Contains(mouseState.Position));
            {
                seconds = 0;
            }

            seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (seconds >= 5 && !exploded)
            {
                seconds = 0;
                explosionInstance.Play();
                exploded = true;
            }
            if (explosionInstance.State == SoundState.Stopped && exploded)
            {
                Exit(); 
            }

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            _spriteBatch.Draw(bombTexture, bombRect, Color.White);
            _spriteBatch.DrawString(bombFont, seconds.ToString("0:00"), new Vector2(270, 200), Color.Black);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
