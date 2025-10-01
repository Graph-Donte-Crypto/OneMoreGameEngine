using SFML.Graphics;
using System.Diagnostics.CodeAnalysis;

namespace SFML.Base
{
    public class ResourceManager
    {
        public Dictionary<string, Font> Fonts { get; set; } = [];
        public ResourceManager() { }

        public Font LoadFont(string alias, string path)
        {
            if (TryLoadFont(alias, path, out var font))
                return font;
            else
                throw new Exception($"Cannot load font with alias ({alias}) by path ({path})");
        }
        public bool TryLoadFont(string alias, string path, [NotNullWhen(true)] out Font? font)
        {
            font = null;
            if (File.Exists(path))
            {
                font = new Font(path);
                Fonts.Add(alias, font);
                return true;
            }
            else return false;
        }
        public Font GetFont(string alias) => Fonts[alias];
    }
}
