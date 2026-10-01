using System.IO;
using Meaf75.Unity;
using UnityEditor;
using UnityEngine;

public class TimeRecorderScriptableObject : ScriptableObject {

    private static TimeRecorderScriptableObject instance;

    const string DEFAULT_FILE_NAME = "time_recorder.json~"; // without the "~" Unity will reimport the file every time it changes if is in /Assets 

    public const string DEFAULT_STORAGE_PATH = "Assets/" + DEFAULT_FILE_NAME;

    private const string CONFIG_ASSET_FOLDER = "Assets/Plugins";
    private const string CONFIG_ASSET_PATH = CONFIG_ASSET_FOLDER + "/TimeRecorderConfig.asset";

    public bool paused;
    public bool useLocalStorage;
    public bool usePrettyFormat;
    public string localStoragePath = DEFAULT_STORAGE_PATH;

    /// <summary> Returns the plugin configuration, looking for it inside the project Assets folder and creating it in Assets/Plugins if it does not exist. </summary>
    public static TimeRecorderScriptableObject Get() {
        if (instance != null) {
            return instance;
        }

        instance = FindConfigInProject();

        if (instance == null) {
            instance = CreateConfigInProject();
        }

        return instance;
    }

    /// <summary> Search an existing configuration asset inside the project Assets folder. The package is immutable, so its copy must never be used. </summary>
    private static TimeRecorderScriptableObject FindConfigInProject() {
        // Prefer the well known location
        var config = AssetDatabase.LoadAssetAtPath<TimeRecorderScriptableObject>(CONFIG_ASSET_PATH);
        if (config != null) {
            return config;
        }

        // Fallback: any other configuration instance stored under the project Assets folder
        var guids = AssetDatabase.FindAssetGUIDs("t:" + typeof(TimeRecorderScriptableObject).Name);
        foreach (var guid in guids) {
            var path = AssetDatabase.GUIDToAssetPath(guid);

            if (path.StartsWith("Assets/")) {
                return AssetDatabase.LoadAssetByGUID<TimeRecorderScriptableObject>(guid);
            }
        }

        return null;
    }

    /// <summary> Creates a new configuration asset inside Assets/Plugins </summary>
    private static TimeRecorderScriptableObject CreateConfigInProject() {
        if (!AssetDatabase.IsValidFolder(CONFIG_ASSET_FOLDER)) {
            AssetDatabase.CreateFolder("Assets", "Plugins");
        }

        var config = CreateInstance<TimeRecorderScriptableObject>();
        AssetDatabase.CreateAsset(config, CONFIG_ASSET_PATH);
        AssetDatabase.SaveAssets();

        Debug.Log($"Time recorder configuration asset created at: {CONFIG_ASSET_PATH}");

        return config;
    }

    public string GetStoragePath() {
        string path = Path.Combine(Application.dataPath, DEFAULT_FILE_NAME);

        if (useLocalStorage && localStoragePath != DEFAULT_STORAGE_PATH) {
            path = localStoragePath;
        }

        return path;
    }

    /// <summary> Loads the time recorder save data, from the local file when useLocalStorage is enabled, otherwise from PlayerPrefs </summary>
    public string LoadSaveData() {
        if (useLocalStorage) {
            string path = GetStoragePath();

            if (File.Exists(path)) {
                return File.ReadAllText(path);
            }

            return "";
        }

        return PlayerPrefs.GetString(TimeRecorderExtras.TIME_RECORDER_REGISTRY, "");
    }

    /// <summary> Deletes the time recorder save data, from the local file when useLocalStorage is enabled, otherwise from PlayerPrefs </summary>
    public void DeleteSaveData() {
        if (useLocalStorage) {
            string path = GetStoragePath();

            if (File.Exists(path)) {
                File.Delete(path);
            }

            return;
        }

        PlayerPrefs.DeleteKey(TimeRecorderExtras.TIME_RECORDER_REGISTRY);
        PlayerPrefs.Save();
    }

}
