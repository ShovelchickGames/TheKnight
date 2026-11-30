using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ShovelchickGames.Startup;
using TheKnight.Data;

namespace TheKnight.Scenes;

/// <summary>Plays the studio intro, holds its last frame, fades out, then moves to the title.</summary>
internal sealed class StudioIntroScene : IScene
{
    private readonly GraphicsDevice _device;
    private readonly GameData _data;
    private readonly StudioIntroSettings _settings;
    private readonly ShovelchickIntro _intro;
    private readonly SpriteBatch _sprites;
    private readonly Texture2D _pixel;
    private TimeSpan _time;

    public StudioIntroScene(GraphicsDevice device, GameData data)
    {
        _device = device;
        _data = data;
        _settings = data.Load<StudioIntroSettings>("SGIntro/SGIntro.json");
        _intro = new ShovelchickIntro(device,
            data.LoadTexture(device, _settings.Ident.WordmarkImage), _settings.Ident);
        _sprites = new SpriteBatch(device);
        _pixel = new Texture2D(device, 1, 1);
        _pixel.SetData([Color.White]);
    }

    private TimeSpan FadeStart => _intro.AnimationDuration + TimeSpan.FromSeconds(_settings.HoldSeconds);

    private TimeSpan FadeDuration => TimeSpan.FromSeconds(_settings.FadeSeconds);

    public IScene Update(TimeSpan elapsed, bool skipPressed)
    {
        _time += elapsed;
        _intro.Advance(elapsed);

        // The last update at full fade is drawn before the title replaces it.
        return skipPressed || _time > FadeStart + FadeDuration
            ? new TitleScene(_device, _data)
            : this;
    }

    public void Draw()
    {
        _intro.Draw();

        if (_time > FadeStart)
        {
            float fade = MathHelper.Clamp((float)((_time - FadeStart) / FadeDuration), 0, 1);
            _sprites.Begin();
            _sprites.Draw(_pixel, _device.Viewport.Bounds, _settings.FadeColor * fade);
            _sprites.End();
        }
    }

    public void Dispose()
    {
        _intro.Dispose();
        _sprites.Dispose();
        _pixel.Dispose();
    }
}
