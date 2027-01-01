// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Reflection;

namespace Valkey.Glide.UnitTests;

public class LoggerTests
{
    [Fact]
    public void SetLoggerConfig_UncreatableLogFile_ThrowsAndKeepsLevel()
    {
        var tempDir = Directory.CreateTempSubdirectory("glide-logger-test-");
        var blockedFile = Path.Combine(tempDir.FullName, "regular_file");
        File.WriteAllText(blockedFile, "content");

        try
        {
            Logger.SetLoggerConfig(Level.Info);

            _ = Assert.Throws<InvalidOperationException>(
                () => Logger.SetLoggerConfig(Level.Error, Path.Combine(blockedFile, "app.log")));
            Assert.Equal(Level.Info, GetLoggerLevel());

            // Logging must keep working after the rejected path.
            Logger.Log(Level.Info, "test", "logging still works after the rejected path");
        }
        finally
        {
            Logger.SetLoggerConfig(Level.Warn);
            tempDir.Delete(recursive: true);
        }
    }

    private static Level GetLoggerLevel()
        => (Level)typeof(Logger)
            .GetField("s_loggerLevel", BindingFlags.NonPublic | BindingFlags.Static)!
            .GetValue(null)!;
}
