using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Meaf75.Unity {

    public class TimeRecorderConfigWindow : EditorWindow, IHasCustomMenu {

        private TextAsset backupTextAsset;

        private Vector2 scrollPos = Vector2.zero;

        private static readonly Vector2 windowSize = new(543, 460);

        private static TimeRecorderConfigWindow instance;

        private static TimeRecorderScriptableObject pluginConfig;

        private double lastRepaintTime;

        [MenuItem("Tools/Time recorder/Time recorder tools")]
        public static void Init() {
            // Get existing open window or if none, make a new one:
            var window = (TimeRecorderConfigWindow)GetWindow(typeof(TimeRecorderConfigWindow));
            window.titleContent = new GUIContent("Time recorder tools");

            window.minSize = windowSize;
            window.maxSize = windowSize;
        }

        private void OnEnable() {
            instance = this;
            pluginConfig = TimeRecorderScriptableObject.Get();

            // Keep the next save countdown updated
            EditorApplication.update += RepaintEverySecond;
        }

        private void OnDisable() {
            EditorApplication.update -= RepaintEverySecond;
        }

        /// <summary> Repaints this window once per second so the countdown label stays updated </summary>
        private void RepaintEverySecond() {
            if (EditorApplication.timeSinceStartup - lastRepaintTime < 1.0) {
                return;
            }

            lastRepaintTime = EditorApplication.timeSinceStartup;
            Repaint();
        }

        void IHasCustomMenu.AddItemsToMenu(GenericMenu menu) {
            GUIContent content = new("Open Calendar window");
            menu.AddItem(content, false, () => {
                TimeRecorderWindow.Init();
            });
        }

        private void OnGUI() {
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            EditorGUILayout.LabelField("Time recorder tools");

            // Pause section
            GUILayout.Space(15);
            EditorGUILayout.LabelField("Pause Time recorder", EditorStyles.boldLabel);

            // State style
            var runningStateLabel = new GUIStyle(EditorStyles.boldLabel) {
                normal = {
                    textColor = pluginConfig.paused ? Color.red : Color.green
                }
            };

            string stateLabel = pluginConfig.paused ? "Paused" : "Running";

            GUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Time recorder is ", EditorStyles.boldLabel);
            EditorGUILayout.LabelField(stateLabel, runningStateLabel);

            // Action btn
            if (GUILayout.Button(TimeRecorderExtras.GetPauseButtonLabelForState(pluginConfig.paused))) {
                ChangeTimeRecorderPauseState(!pluginConfig.paused);
            }
            GUILayout.EndHorizontal();

            // Next save countdown section
            GUILayout.Space(15);
            EditorGUILayout.LabelField("Next save", EditorStyles.boldLabel);

            var nextSaveTime = TimeRecorder.nextSaveTime;
            var timeUntilNextSave = nextSaveTime - DateTime.Now;

            if (nextSaveTime == DateTime.MinValue) {
                EditorGUILayout.LabelField("Not started yet. Waiting for the first save cycle...");
            } else if (timeUntilNextSave <= TimeSpan.Zero) {
                EditorGUILayout.LabelField("Saving now...");
            } else {
                EditorGUILayout.LabelField($"Next save in {timeUntilNextSave.Minutes:00}:{timeUntilNextSave.Seconds:00}");
            }

            // Save location section
            EditorGUI.BeginChangeCheck();

            GUILayout.Space(15);
            EditorGUILayout.LabelField("Save location", EditorStyles.boldLabel);
            GUILayout.BeginVertical(EditorStyles.helpBox);
            pluginConfig.useLocalStorage = EditorGUILayout.Toggle("Use local storage", pluginConfig.useLocalStorage);

            if (pluginConfig.useLocalStorage) {
                pluginConfig.localStoragePath = EditorGUILayout.TextField("Backup file path: ", pluginConfig.localStoragePath);
                pluginConfig.usePrettyFormat = EditorGUILayout.Toggle("Use pretty format", pluginConfig.usePrettyFormat);
            }

            GUILayout.EndVertical();

            if (EditorGUI.EndChangeCheck()) {
                EditorUtility.SetDirty(pluginConfig);
            }

            // Backup section
            GUILayout.Space(15);
            EditorGUILayout.LabelField("Backup", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Generate a json file with your Time recorder work time data");

            if (!pluginConfig.useLocalStorage) {
                using (new EditorGUI.DisabledScope(true)) {
                    EditorGUILayout.TextField("Backup path:", TimeRecorderScriptableObject.DEFAULT_STORAGE_PATH);
                }
            }

            if (GUILayout.Button("Generate backup")) {
                GenerateBackup();
            }

            // Restore section
            GUILayout.Space(15);
            EditorGUILayout.LabelField("Restore from file", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Drag here any valid json file with the time recorder format and restore your work time");

            backupTextAsset = EditorGUILayout.ObjectField("Backup file", backupTextAsset, typeof(TextAsset), false) as TextAsset;

            if (GUILayout.Button("Restore from backup")) {
                RestoreFromBackup();
            }

            EditorGUILayout.EndScrollView();
        }

        void GenerateBackup() {
            string path = pluginConfig.GetStoragePath();
            TimeRecorder.SaveTimeRecorded();
            Debug.Log("Your time recorder backup was written at " + path);

            AssetDatabase.Refresh();
        }

        void RestoreFromBackup() {

            if (!backupTextAsset) {
                Debug.LogError("First select a backup file");
                return;
            }

            string timeRecorderJson = backupTextAsset.text;

            TimeRecorderInfo timeRecorderInfoData;

            try {
                // Get data
                timeRecorderInfoData = JsonUtility.FromJson<TimeRecorderInfo>(timeRecorderJson);
            } catch (Exception) {
                Debug.LogError("Your time recorder registry JSON file data is corrupted, please try another valid file. I'm sorry");
                return;
            }

            PlayerPrefs.SetString(TimeRecorderExtras.TIME_RECORDER_REGISTRY, timeRecorderJson);
            PlayerPrefs.Save();

            // Override loaded data with file data new one
            TimeRecorder.timeRecorderInfo = timeRecorderInfoData;

            Debug.Log("Your time recorder registry was restored from the given file");

            if (TimeRecorderWindow.Instance) {
                TimeRecorderWindow.Instance.RepaintWindow();
            }
        }

        public static void ChangeTimeRecorderPauseState(bool paused) {
            pluginConfig.paused = paused;

            var calendarWindow = TimeRecorderWindow.Instance;

            if (calendarWindow) {    // Update calendar window
                calendarWindow.UpdatePausedState(pluginConfig.paused);
            }

            string state = paused ? "Paused" : "Runnning";

            Debug.Log($"Time recorder is now: {state}");

            if (instance)    // Update this window
                instance.Repaint();

            if (!pluginConfig) {
                pluginConfig = TimeRecorderScriptableObject.Get();
            }

            EditorUtility.SetDirty(pluginConfig);
        }
    }
}