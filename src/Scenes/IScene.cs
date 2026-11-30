namespace TheKnight.Scenes;

/// <summary>One screen of the game. The scene owns the graphics resources it creates.</summary>
internal interface IScene : IDisposable
{
    /// <summary>Advances the scene.</summary>
    /// <param name="elapsed">Time since the previous update.</param>
    /// <param name="skipPressed">True on the update where the player first asks to skip.</param>
    /// <returns>This scene to stay on it, or the scene that replaces it.</returns>
    IScene Update(TimeSpan elapsed, bool skipPressed);

    void Draw();
}
