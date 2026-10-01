using System.IO;
using UnityEditor;

public static class PackageExporter {

    const string PLUGIN_NAME = "TimeRecorder";
    const string PACKAGE_NAME = "com.meaf75.timerecorder";


    [MenuItem("Tools/Time recorder/Export Time Recorder Package")]
    public static void ExportTimeRecorder() {
        string outputFileName = $"{PLUGIN_NAME}.unitypackage";
        string packageName = PACKAGE_NAME;
        string sourcePath = $"Packages/{packageName}";
        string tempPackagesAssetPath = $"Assets/Plugins/{PLUGIN_NAME}";
        string targetPath = $"{tempPackagesAssetPath}";

        // Clean target folder
        if (Directory.Exists(targetPath))
            Directory.Delete(targetPath, true);

        CopyDirectory(sourcePath, targetPath);

        // Export
        AssetDatabase.Refresh();
        AssetDatabase.ExportPackage(targetPath, outputFileName, ExportPackageOptions.Recurse);

        // Open in file explorer
        EditorUtility.RevealInFinder(Path.GetFullPath(outputFileName));

        // Cleanup
        Directory.Delete(tempPackagesAssetPath, true);
        File.Delete(tempPackagesAssetPath + ".meta");
        AssetDatabase.Refresh();
    }

    static void CopyDirectory(string sourceDir, string destinationDir) {
        Directory.CreateDirectory(destinationDir);
        foreach (var file in Directory.GetFiles(sourceDir)) {
            if (Path.GetFileName(file) == ".meta") continue;
            File.Copy(file, Path.Combine(destinationDir, Path.GetFileName(file)));
        }
        foreach (var dir in Directory.GetDirectories(sourceDir)) {
            CopyDirectory(dir, Path.Combine(destinationDir, Path.GetFileName(dir)));
        }
    }
}
