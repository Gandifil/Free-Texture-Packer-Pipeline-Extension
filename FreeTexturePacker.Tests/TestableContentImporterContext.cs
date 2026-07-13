namespace FreeTexturePacker.Tests;

using System.Collections.Generic;
using Microsoft.Xna.Framework.Content.Pipeline;
using Xunit.Abstractions;

public class TestableContentImporterContext : ContentImporterContext
{
    private readonly ITestOutputHelper _output;
    public string IntermediateDirectoryValue { get; set; } = "/intermediate/";
    public string OutputDirectoryValue { get; set; } = "/bin/Windows/";

    public TestableContentImporterContext(ITestOutputHelper output)
    {
        _output = output;
    }

    public override string IntermediateDirectory => IntermediateDirectoryValue;
    public override string OutputDirectory => OutputDirectoryValue;

    public override ContentBuildLogger Logger => new TestableContentBuildLogger(_output);

    public override void AddDependency(string filename)
    {
        if (!string.IsNullOrWhiteSpace(filename))
        {
            _output.WriteLine($"[Dependency Added] {filename}");
        }
    }

    private sealed class TestableContentBuildLogger : ContentBuildLogger
    {
        private readonly ITestOutputHelper _output;

        public TestableContentBuildLogger(ITestOutputHelper output)
        {
            _output = output;
        }

        public override void LogImportantMessage(string message, params object[] messageArgs)
        {
            var formattedMsg = string.Format(message, messageArgs);
            _output.WriteLine($"[IMPORTANT] {formattedMsg}");
        }

        public override void LogMessage(string message, params object[] messageArgs)
        {
            var formattedMsg = string.Format(message, messageArgs);
            _output.WriteLine($"[MSG] {formattedMsg}");
        }

        public override void LogWarning(string helpLink, ContentIdentity contentIdentity, string message,
            params object[] messageArgs)
        {
            var formattedMsg = string.Format(message, messageArgs);
            _output.WriteLine($"[WARN] {formattedMsg}");
        }
    }
}