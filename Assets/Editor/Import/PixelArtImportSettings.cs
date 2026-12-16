namespace BuildLife.Editor.Import
{
    /// <summary>
    /// The import values every pixel-art texture in the project receives.
    /// Plain data, so the rule that decides and the importer that applies stay separate.
    /// </summary>
    public readonly struct PixelArtImportSettings
    {
        /// <summary>Source pixels per world unit. 16 makes one 16x16 tile one unit.</summary>
        public int PixelsPerUnit { get; }

        /// <summary>Creates the settings.</summary>
        /// <param name="pixelsPerUnit">Source pixels per world unit; must be positive.</param>
        public PixelArtImportSettings(int pixelsPerUnit)
        {
            if (pixelsPerUnit <= 0)
            {
                throw new System.ArgumentOutOfRangeException(nameof(pixelsPerUnit), "Must be positive.");
            }

            PixelsPerUnit = pixelsPerUnit;
        }
    }
}
