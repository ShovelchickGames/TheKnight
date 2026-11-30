using Microsoft.Xna.Framework;

namespace ShovelchickGames.Startup;

/// <summary>What the studio ident shows and when. Sizes and positions are canvas pixels.</summary>
internal sealed record ShovelchickIntroSettings(
    string WordmarkImage,
    float WordmarkOffset,
    Color InkColor,
    Color BackgroundColor,
    int CanvasWidth,
    int CanvasHeight,
    float Ground,
    float Center,
    ShovelchickTimeline Timeline,
    ShovelchickOutlinePoint[] Outline);

/// <summary>When each part of the ident finishes, in seconds from its start.</summary>
internal sealed record ShovelchickTimeline(
    float WalkEnd, float TurnEnd, float LiftEnd, float Impact, float Recovery, float End);

/// <summary>Left and right edges of the body at one height of the side profile, with the matching front width.</summary>
internal sealed record ShovelchickOutlinePoint(float Y, float Left, float Right, float FrontWidth);
