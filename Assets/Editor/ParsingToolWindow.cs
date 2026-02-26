#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Parsing
{
#if UNITY_EDITOR
    public class ParsingToolWindow : EditorWindow
    {
    #region Fields
        private ParsingDatabase _db;
        private string _sentence = "";
        private Vector2 _scroll;
        private bool _autoCheck = false;
        private ParsingCode _lastResult;
    #endregion

    #region Static Methods
        [MenuItem("Window/Parsing Tool")]
        public static void ShowWindow()
        {
            var w = GetWindow<ParsingToolWindow>("AVATARIS - Parsing Tool");
            w.minSize = new Vector2(450, 300);
        }
    #endregion

    #region Unity Methods
        void OnEnable()
        {
            // Subscribe to EditorUpdate
            EditorApplication.update += OnEditorUpdate;
        }

        void OnDisable()
        {
            // Subscribe from EditorUpdate
            EditorApplication.update -= OnEditorUpdate;
        }

        void OnEditorUpdate()
        {
            if (_autoCheck)
            {
                Repaint();
            }
        }

        void OnGUI()
        {
            GUILayout.Label("PARSING TOOL", EditorStyles.boldLabel);
            
            EditorGUILayout.BeginHorizontal();
            // DATABASE field
            _db = (ParsingDatabase)EditorGUILayout.ObjectField("Database",
                _db, typeof(ParsingDatabase), false);
            
            // CREATE DATABASE button
            if (GUILayout.Button("Create", GUILayout.Width(60)))
            {
                CreateNewDatabase();
            }
            // FIND DATABASE asset button
            if (_db != null && GUILayout.Button("Ping", GUILayout.Width(60)))
            {
                EditorGUIUtility.PingObject(_db);
            }
            EditorGUILayout.EndHorizontal();
            
            // SENTENCE field
            EditorGUILayout.LabelField("Sentence to parse:");
            EditorGUI.BeginChangeCheck();
            _sentence = EditorGUILayout.TextField(_sentence);
            
            // if autocheck toggle is on, then PARSE
            if (EditorGUI.EndChangeCheck() && _autoCheck)
            {
                RunParse();
            }

            EditorGUILayout.BeginHorizontal();
            // PARSE SENTENCE button
            if (GUILayout.Button("Check"))
            {
                RunParse();
            }
            // AUTO-CHECK toggle
            _autoCheck = EditorGUILayout.ToggleLeft("Auto-check", _autoCheck, GUILayout.Width(100));
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.Space();
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            
            // If we parsed some sentence, then show RESULTS. If not, trigger help box
            if (_lastResult != null)
            {
                EditorGUILayout.LabelField("Best match:", EditorStyles.boldLabel);
                EditorGUILayout.LabelField($"Pattern: {_lastResult.Pattern}");
                EditorGUILayout.LabelField($"Priority: {_lastResult.Priority.ToString()}");
                
            }
            else
            {
                EditorGUILayout.HelpBox("No results yet. Type a sentence and press Check.", MessageType.Info);
            }
            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();
            // EXAMPLE label field. TODO: Improve explanation.
            EditorGUILayout.LabelField("Example:", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Add codes like:\nCode: &like &banana[s]\nPriority: 5\nCode: &prefer &strawberr[y/ies]\nPriority: 10\n\nThen sentence: \"I like bananas, but I prefer strawberries!\" → the PreferStrawberry (priority 10) will be reported.",
                MessageType.None);
            
        }
    #endregion

    #region Private Methods
        private void CreateNewDatabase()
        {
            string path = EditorUtility.SaveFilePanelInProject("Create parsing database", 
                "ParsingDatabase", "asset", "Choose save location");
            
            if (string.IsNullOrEmpty(path))
            {
                return;
            }
            
            var asset = CreateInstance<ParsingDatabase>();
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            _db = asset;
        }

        private void RunParse()
        {
            if (_db == null)
            {
                EditorUtility.DisplayDialog("No database", 
                    "Please assign or create a ParsingDatabase asset first.", "OK");
                return;
            }

            _lastResult = SentenceParser.FindBestMatch(_sentence ?? "", _db.Codes);
        }
    #endregion
    }
#endif
}

