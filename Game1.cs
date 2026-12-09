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

        Texture2D pliersTexture;
        Rectangle pliersRect;
        Texture2D explosionTexture;
        Rectangle explosionRect;
        SpriteFont bombFont;
        Texture2D bombTexture;
        Rectangle bombRect;
        SoundEffect explosion;
        SoundEffectInstance explosionInstance;
        Rectangle greenWireRect;
        Rectangle redWireRect;

        Rectangle window;

        float seconds;
        bool exploded;
        bool detonation;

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
            
            bombRect = new Rectangle(50, 50, 700, 400);
            resetRect = new Rectangle(253, 132, 10, 17);
            explosionRect = new Rectangle(50, 50, 700, 400);
            pliersRect = new Rectangle(0, 0, 175, 165);
            greenWireRect = new Rectangle(547, 168,50 ,50);
            redWireRect = new Rectangle(726, 181, 25, 25);

            exploded = false;
            detonation = false;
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
            explosionTexture = Content.Load<Texture2D>("explosionT");
            pliersTexture = Content.Load<Texture2D>("pliers");
            explosionInstance = explosion.CreateInstance();

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
             this.Window.Title = mouseState.Position.ToString();

            pliersRect.Location = mouseState.Position;

            mouseState = Mouse.GetState();
            if (mouseState.LeftButton == ButtonState.Pressed && resetRect.Contains(mouseState.Position))
            {
                seconds = 0;
            }

            if (mouseState.LeftButton == ButtonState.Pressed && greenWireRect.Contains(mouseState.Position))
            {
                seconds = 0;
                explosionInstance.Play();
                exploded = true;
                detonation = true;
            }

            if (mouseState.LeftButton ==ButtonState.Pressed && redWireRect.Contains(mouseState.Position))
            {
                Exit();
            }

            seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (seconds >= 15 && !exploded)
            {
                seconds = 0;
                explosionInstance.Play();
                exploded = true;
                detonation = true;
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
            _spriteBatch.Draw(pliersTexture, pliersRect, Color.White);


            if (detonation == true)
            {
                _spriteBatch.Draw(explosionTexture, explosionRect, Color.White);
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
