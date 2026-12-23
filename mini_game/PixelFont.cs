using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace mini_game;

/// <summary>
/// A tiny built-in pixel font (3×5 pixels per character), so no font files
/// or content pipeline are needed for text.
/// Supports digits, capital letters, space and a few punctuation marks.
/// </summary>
public sealed class PixelFont : IDisposable
{
    private const int GlyphWidth = 3;
    private const int GlyphHeight = 5;

    // Each string is one row of pixels of the character, '#' = pixel on.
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

    /// <summary>Width of the text in pixels at the given scale.</summary>
    public static int MeasureWidth(string text, int scale) =>
        text.Length == 0 ? 0 : (text.Length * (GlyphWidth + 1) - 1) * scale;

    public static int MeasureHeight(int scale) => GlyphHeight * scale;

    public void Draw(SpriteBatch spriteBatch, string text, Vector2 position, int scale, Color color)
    {
        int x = (int)position.X;
        int y = (int)position.Y;

        foreach (char c in text.ToUpperInvariant())
        {
            if (Glyphs.TryGetValue(c, out string[] rows))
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
