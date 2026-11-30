using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ShovelchickGames.Startup;

namespace TheKnight.Data;

// The shapes of the JSON files in AppData.

/// <summary>AppData/game.json</summary>
internal sealed record GameSettings(string WindowTitle, int WindowWidth, int WindowHeight);

/// <summary>AppData/input.json</summary>
internal sealed record InputSettings(InputBinding Skip, InputBinding Quit);

internal sealed record InputBinding(Keys[] Keys, Buttons[] Buttons)
{
    public bool IsDown(KeyboardState keyboard, GamePadState gamePad) =>
        Array.Exists(Keys, keyboard.IsKeyDown) || Array.Exists(Buttons, gamePad.IsButtonDown);
}

/// <summary>AppData/SGIntro/SGIntro.json</summary>
internal sealed record StudioIntroSettings(
    float HoldSeconds, float FadeSeconds, Color FadeColor, ShovelchickIntroSettings Ident);

/// <summary>AppData/TitleScreen/titleScreen.json</summary>
internal sealed record TitleSettings(
    Color BackgroundColor,
    string TopWordImage,
    string MainWordImage,
    float MainWordWidthFraction,
    float MaxHeightFraction,
    float WordGapFraction,
    PlayButtonSettings PlayButton);

internal sealed record PlayButtonSettings(
    string Image, float DelaySeconds, float HeightFraction, float MaxSpaceFraction);
