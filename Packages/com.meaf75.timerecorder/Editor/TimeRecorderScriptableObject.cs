using System.IO;
using UnityEditor;
using UnityEngine;

public class TimeRecorderScriptableObject : ScriptableObject {

    private static TimeRecorderScriptableObject instance;

    public const string DEFAULT_STORAGE_PATH = "Assets/time_recorder.json";

    public bool paused;
    public bool useLocalStorage;
    public bool usePrettyFormat;
    public string localStoragePath = DEFAULT_STORAGE_PATH;

    public static TimeRecorderScriptableObject Get() {
        if (instance != null) {
            return instance;
        }

        var guids = AssetDatabase.FindAssetGUIDs("t:" + typeof(TimeRecorderScriptableObject).Name);

        if (guids.Length == 0) {
            return null;
        }

        var scriptableGuid = guids[0];
        instance = AssetDatabase.LoadAssetByGUID<TimeRecorderScriptableObject>(scriptableGuid);
        return instance;
    }

    public string GetStoragePath() {
        string path = "";

        if (useLocalStorage) {
            if (localStoragePath == TimeRecorderScriptableObject.DEFAULT_STORAGE_PATH) {
                path = Path.Combine(Application.dataPath, "time_recorder.json");
            } else {
                path = localStoragePath;
            }
        }

        return path;
    }
}
