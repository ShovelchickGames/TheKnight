using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheKnight.Data;

/// <summary>Reads the files in the AppData folder that define the game. Owns the textures it loads.</summary>
internal sealed class GameData(string root) : IDisposable
{
    // A missing or misspelled setting is an error, so a typo cannot be silently ignored.
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        NumberHandling = JsonNumberHandling.Strict,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
        Converters = { new HexColorConverter(), new JsonStringEnumConverter() },
    };

    private readonly Dictionary<string, Texture2D> _textures = [];

    public T Load<T>(string file)
    {
        string path = Path.Combine(root, file);
        try
        {
            using FileStream stream = File.OpenRead(path);
            return JsonSerializer.Deserialize<T>(stream, Options)
                ?? throw new InvalidDataException($"{path} is empty.");
        }
        catch (JsonException error)
        {
            throw new InvalidDataException($"{path} is not valid: {error.Message}", error);
        }
    }

    public Texture2D LoadTexture(GraphicsDevice device, string file)
    {
        if (!_textures.TryGetValue(file, out Texture2D? texture))
        {
            using FileStream stream = File.OpenRead(Path.Combine(root, file));
            texture = Texture2D.FromStream(device, stream, DefaultColorProcessors.PremultiplyAlpha);
            _textures.Add(file, texture);
        }

        return texture;
    }

    public void Dispose()
    {
        foreach (Texture2D texture in _textures.Values)
            texture.Dispose();
        _textures.Clear();
    }

    /// <summary>Reads colours written as "#RRGGBB".</summary>
    private sealed class HexColorConverter : JsonConverter<Color>
    {
        public override Color Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
        {
            string? text = reader.GetString();
            if (text is ['#', .. var digits] && digits.Length == 6
                && uint.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint rgb))
            {
                return new Color((int)(rgb >> 16), (int)(rgb >> 8) & 255, (int)rgb & 255);
            }

            throw new JsonException($"\"{text}\" is not a colour in the form #RRGGBB.");
        }

        public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options) =>
            writer.WriteStringValue($"#{value.R:X2}{value.G:X2}{value.B:X2}");
    }
}
