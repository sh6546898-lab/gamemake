using UnityEditor;
using UnityEngine;

namespace BuildLife.Editor.Import
{
    /// <summary>
    /// Imports every texture under Assets/Art as crisp pixel-art sprites:
    /// point filtering, no compression, no mipmaps, 16 pixels per unit.
    /// Settings are re-applied on every import, so change them here, not per file.
    /// </summary>
    public sealed class PixelArtTexturePostprocessor : AssetPostprocessor
    {
        /// <summary>The project's pixel-art rule: the composition point for this importer.</summary>
        internal static readonly PixelArtImportRule Rule =
            new PixelArtImportRule("Assets/Art", new PixelArtImportSettings(pixelsPerUnit: 16));

        private void OnPreprocessTexture()
        {
            if (!Rule.AppliesTo(assetPath))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = Rule.Settings.PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
        }
    }
}
