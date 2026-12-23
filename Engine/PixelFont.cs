using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MiniGame.Engine;

/// <summary>
/// Eine winzige eingebaute Pixel-Schrift (3×5 Pixel pro Zeichen), damit für
/// Text keine Font-Dateien oder Content-Pipeline nötig sind.
/// Unterstützt Ziffern, Grossbuchstaben, Leerzeichen und ein paar Satzzeichen.
/// </summary>
public sealed class PixelFont : IDisposable
{
    private const int GlyphWidth = 3;
    private const int GlyphHeight = 5;

    // Jede Zeile ist eine Pixelzeile des Zeichens, '#' = Pixel an.
    private static readonly Dictionary<char, string[]> Glyphs = new()
    {
        ['0'] = ["###", "#.#", "#.#", "#.#", "###"],
        ['1'] = [".#.", "##.", ".#.", ".#.", "###"],
        ['2'] = ["###", "..#", "###", "#..", "###"],
        ['3'] = ["###", "..#", "###", "..#", "###"],
        ['4'] = ["#.#", "#.#", "###", "..#", "..#"],
        ['5'] = ["###", "#..", "###", "..#", "###"],
        ['6'] = ["###", "#..", "###", "#.#", "###"],
        ['7'] = ["###", "..#", "..#", "..#", "..#"],
        ['8'] = ["###", "#.#", "###", "#.#", "###"],
        ['9'] = ["###", "#.#", "###", "..#", "###"],
        ['A'] = ["###", "#.#", "###", "#.#", "#.#"],
        ['B'] = ["##.", "#.#", "##.", "#.#", "##."],
        ['C'] = ["###", "#..", "#..", "#..", "###"],
        ['D'] = ["##.", "#.#", "#.#", "#.#", "##."],
        ['E'] = ["###", "#..", "##.", "#..", "###"],
        ['F'] = ["###", "#..", "##.", "#..", "#.."],
        ['G'] = ["###", "#..", "#.#", "#.#", "###"],
        ['H'] = ["#.#", "#.#", "###", "#.#", "#.#"],
        ['I'] = ["###", ".#.", ".#.", ".#.", "###"],
        ['J'] = ["..#", "..#", "..#", "#.#", "###"],
        ['K'] = ["#.#", "#.#", "##.", "#.#", "#.#"],
        ['L'] = ["#..", "#..", "#..", "#..", "###"],
        ['M'] = ["#.#", "###", "###", "#.#", "#.#"],
        ['N'] = ["##.", "#.#", "#.#", "#.#", "#.#"],
        ['O'] = ["###", "#.#", "#.#", "#.#", "###"],
        ['P'] = ["###", "#.#", "###", "#..", "#.."],
        ['Q'] = ["###", "#.#", "#.#", "###", "..#"],
        ['R'] = ["##.", "#.#", "##.", "#.#", "#.#"],
        ['S'] = ["###", "#..", "###", "..#", "###"],
        ['T'] = ["###", ".#.", ".#.", ".#.", ".#."],
        ['U'] = ["#.#", "#.#", "#.#", "#.#", "###"],
        ['V'] = ["#.#", "#.#", "#.#", "#.#", ".#."],
        ['W'] = ["#.#", "#.#", "###", "###", "#.#"],
        ['X'] = ["#.#", "#.#", ".#.", "#.#", "#.#"],
        ['Y'] = ["#.#", "#.#", ".#.", ".#.", ".#."],
        ['Z'] = ["###", "..#", ".#.", "#..", "###"],
        [' '] = ["...", "...", "...", "...", "..."],
        [':'] = ["...", ".#.", "...", ".#.", "..."],
        ['.'] = ["...", "...", "...", "...", ".#."],
        ['-'] = ["...", "...", "###", "...", "..."],
        ['='] = ["...", "###", "...", "###", "..."],
        ['!'] = [".#.", ".#.", ".#.", "...", ".#."],
    };

    private readonly Texture2D _pixel;

    public PixelFont(GraphicsDevice device)
    {
        _pixel = new Texture2D(device, 1, 1);
        _pixel.SetData([Color.White]);
    }

    /// <summary>Breite des Textes in Pixeln bei gegebener Skalierung.</summary>
    public static int MeasureWidth(string text, int scale) =>
        text.Length == 0 ? 0 : (text.Length * (GlyphWidth + 1) - 1) * scale;

    public static int MeasureHeight(int scale) => GlyphHeight * scale;

    public void Draw(SpriteBatch spriteBatch, string text, Vector2 position, int scale, Color color)
    {
        int x = (int)position.X;
        int y = (int)position.Y;

        foreach (char c in text.ToUpperInvariant())
        {
            if (Glyphs.TryGetValue(c, out string[]? rows))
            {
                for (int row = 0; row < GlyphHeight; row++)
                    for (int col = 0; col < GlyphWidth; col++)
                        if (rows[row][col] == '#')
                            spriteBatch.Draw(_pixel,
                                new Rectangle(x + col * scale, y + row * scale, scale, scale),
                                color);
            }

            x += (GlyphWidth + 1) * scale;
        }
    }

    public void Dispose() => _pixel.Dispose();
}
