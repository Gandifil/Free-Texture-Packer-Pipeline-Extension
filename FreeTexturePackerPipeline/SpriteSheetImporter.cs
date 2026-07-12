using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework.Content.Pipeline;

namespace FreeTexturePackerPipeline;

[ContentImporter(".spritesheet", DisplayName = "Sprite Sheet Importer", DefaultProcessor = nameof(SpriteSheetProcessor))]
public class SpriteSheetImporter : ContentImporter<SpriteSheetContent>
{
    public override SpriteSheetContent Import(string filename, ContentImporterContext context)
    {
        ArgumentNullException.ThrowIfNull(filename);
        
        context.Logger.LogMessage(filename);
        var getJson = File.ReadAllText(filename);

        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        jsonOptions.Converters.Add(new TruncateDoubleToIntConverter());
        var asset = JsonSerializer.Deserialize<SpriteSheetAsset>(getJson, jsonOptions);

        if (asset == null)
        {
            throw new NullReferenceException(nameof(asset));
        }
        context.Logger.LogMessage("Importing Dependency " + asset.texture);
        asset.texture = Path.Combine((Path.GetDirectoryName(filename) ?? string.Empty), asset.texture);
        context.AddDependency(asset.texture);
        context.Logger.LogMessage("Importing finished " + asset.texture);
        return new SpriteSheetContent() { Identity = new ContentIdentity(filename), Asset=asset, Json = getJson };
    }
}
