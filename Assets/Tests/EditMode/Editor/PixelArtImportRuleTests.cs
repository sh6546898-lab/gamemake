using System;
using BuildLife.Editor.Import;
using NUnit.Framework;

namespace BuildLife.Editor.Tests
{
    public class PixelArtImportRuleTests
    {
        private const string ArtFolder = "Assets/Art";

        private static PixelArtImportRule CreateRule() =>
            new PixelArtImportRule(ArtFolder, new PixelArtImportSettings(pixelsPerUnit: 16));

        [Test]
        public void AppliesTo_TextureInsideArtFolder_ReturnsTrue()
        {
            Assert.IsTrue(CreateRule().AppliesTo("Assets/Art/Kenney/TinyTown/tile_0000.png"));
        }

        [Test]
        public void AppliesTo_TextureOutsideArtFolder_ReturnsFalse()
        {
            Assert.IsFalse(CreateRule().AppliesTo("Assets/Settings/Renderer2D.asset"));
        }

        [Test]
        public void AppliesTo_SiblingFolderSharingPrefix_ReturnsFalse()
        {
            Assert.IsFalse(CreateRule().AppliesTo("Assets/Artwork/hero.png"));
        }

        [Test]
        public void AppliesTo_BackslashPath_ReturnsTrue()
        {
            Assert.IsTrue(CreateRule().AppliesTo("Assets\\Art\\hero.png"));
        }

        [Test]
        public void AppliesTo_EmptyPath_ReturnsFalse()
        {
            Assert.IsFalse(CreateRule().AppliesTo(string.Empty));
        }

        [Test]
        public void Constructor_EmptyFolder_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                new PixelArtImportRule(" ", new PixelArtImportSettings(pixelsPerUnit: 16)));
        }

        [Test]
        public void SettingsConstructor_ZeroPixelsPerUnit_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new PixelArtImportSettings(pixelsPerUnit: 0));
        }
    }
}
