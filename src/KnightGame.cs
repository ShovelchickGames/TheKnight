using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using TheKnight.Data;
using TheKnight.Scenes;

namespace TheKnight;

/// <summary>
/// The main game class: owns the graphics device manager and the current scene, and drives the game loop.
/// </summary>
public class KnightGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly GameData _data = new(Path.Combine(AppContext.BaseDirectory, "AppData"));
    private readonly InputSettings _input;
    private IScene? _scene;
    private bool _skipWasDown;

    public KnightGame()
    {
        GameSettings settings = _data.Load<GameSettings>("game.json");
        _input = _data.Load<InputSettings>("input.json");
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = settings.WindowWidth,
            PreferredBackBufferHeight = settings.WindowHeight,
        };
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = settings.WindowTitle;
    }

    protected override void LoadContent()
    {
        _scene = new StudioIntroScene(GraphicsDevice, _data);
    }

    protected override void UnloadContent()
    {
        _scene?.Dispose();
        _scene = null;
        _data.Dispose();
        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        GamePadState gamePad = GamePad.GetState(PlayerIndex.One);
        KeyboardState keyboard = Keyboard.GetState();
        if (_input.Quit.IsDown(keyboard, gamePad))
        {
            Exit();
        }

        bool skipDown = _input.Skip.IsDown(keyboard, gamePad);

        // Scenes pause while the window is in the background.
        if (_scene is { } scene && IsActive)
        {
            IScene next = scene.Update(gameTime.ElapsedGameTime, skipDown && !_skipWasDown);
            if (next != scene)
            {
                scene.Dispose();
                _scene = next;
            }
        }

        _skipWasDown = skipDown;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _scene?.Draw();
        base.Draw(gameTime);
    }
}
