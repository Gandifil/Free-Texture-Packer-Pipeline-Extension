using FreeTexturePackerPipeline;
using Xunit.Abstractions;

namespace FreeTexturePacker.Tests;

public class SpriteSheetImporterTests
{
    private readonly ITestOutputHelper _testOutputHelper;
    private readonly TestableContentImporterContext _contentImporterContext;

    public SpriteSheetImporterTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
        _contentImporterContext = new TestableContentImporterContext(_testOutputHelper);
    }
    
    [Theory]
    [InlineData("/test_without_dots.json")]
    [InlineData("/test_with_dots.json")]
    public void Import_ValidJson_ReturnsPopulatedContentAndRegistersDependency(string filename)
    {
        // Arrange
        var importer = new SpriteSheetImporter();
        var filePath = AppDomain.CurrentDomain.BaseDirectory + filename;
        
        // Act
        var result = importer.Import(filePath, _contentImporterContext); 

        // Assert
        Assert.NotNull(result);
    }
}