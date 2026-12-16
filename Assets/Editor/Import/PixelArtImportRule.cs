using System;

namespace BuildLife.Editor.Import
{
    /// <summary>
    /// Decides which textures are pixel art. Pure logic with no Unity editor calls,
    /// so it is unit-testable; <see cref="PixelArtTexturePostprocessor"/> applies the result.
    /// </summary>
    public sealed class PixelArtImportRule
    {
        private readonly string _folderPrefix;

        /// <summary>The settings to apply to every texture this rule matches.</summary>
        public PixelArtImportSettings Settings { get; }

        /// <summary>Creates a rule for one folder.</summary>
        /// <param name="folder">Project-relative folder, e.g. "Assets/Art". Every texture under it is pixel art.</param>
        /// <param name="settings">The import settings those textures receive.</param>
        public PixelArtImportRule(string folder, PixelArtImportSettings settings)
        {
            if (string.IsNullOrWhiteSpace(folder))
            {
                throw new ArgumentException("Folder must be named.", nameof(folder));
            }

            _folderPrefix = Normalize(folder).TrimEnd('/') + "/";
            Settings = settings;
        }

        /// <summary>True when the asset at <paramref name="assetPath"/> lies under the rule's folder.</summary>
        /// <param name="assetPath">Project-relative asset path, with either slash style.</param>
        public bool AppliesTo(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                return false;
            }

            return Normalize(assetPath).StartsWith(_folderPrefix, StringComparison.OrdinalIgnoreCase);
        }

        private static string Normalize(string path) => path.Replace('\\', '/');
    }
}
