using System;

namespace BetterBuildSettings.Core.Output
{
    [Serializable]
    public class BuildOutputSettings
    {
        public string OutputRoot = "Builds";
        public bool DevelopmentBuild;
        public bool AskForOutputRootBeforeBuild = true;
        public bool IsOpenAfterBuild = true;

        public string BuildFolderPattern = "%configName%_%date:yyyyMMdd_HHmmss%";
        public string ExecutableNamePattern = "%productName%";
    }
}