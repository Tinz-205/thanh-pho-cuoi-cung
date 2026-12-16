using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.Callbacks;
using UnityEditor.UIElements;
using MapGen.Graph;

namespace MapGen.Editor {
    public class LevelGraphEditor : EditorWindow {
        private LevelGraphView _graphView;
        private LevelGraph _currentGraph;
        private Label _graphFileNameLabel;

        [MenuItem("MapGen/Level Graph Editor")]
        public static void OpenWindow() {
            LevelGraphEditor wnd = GetWindow<LevelGraphEditor>();
            wnd.titleContent = new GUIContent("Level Graph Editor");
        }

        [OnOpenAsset]
        public static bool OnOpenAsset(EntityId instanceID, int line) {
            if (EditorUtility.EntityIdToObject(instanceID) is LevelGraph graph) {
                LevelGraphEditor window = GetWindow<LevelGraphEditor>();
                window.titleContent = new GUIContent($"Editor - {graph.name}");
                window.LoadGraph(graph);
                return true;
            }
            return false;
        }

        public void CreateGUI() {
            _graphView = new LevelGraphView { name = "Level Graph" };
            _graphView.StretchToParentSize();
            rootVisualElement.Add(_graphView);

            // Tạo Toolbar
            var toolbar = new Toolbar();

            var saveButton = new Button(() => SaveGraph());
            saveButton.text = "Save Graph";
            toolbar.Add(saveButton);

            _graphFileNameLabel = new Label("No graph loaded.");
            toolbar.Add(_graphFileNameLabel);

            rootVisualElement.Add(toolbar);
        }

        private void LoadGraph(LevelGraph graph) {
            _currentGraph = graph;
            _graphFileNameLabel.text = graph.name;
            _graphView.PopulateView(graph);
        }

        private void SaveGraph() {
            if (_currentGraph == null) {
                EditorUtility.DisplayDialog("No Graph", "No graph asset is currently loaded.", "OK");
                return;
            }
            _graphView.SaveChanges(_currentGraph);
            EditorUtility.SetDirty(_currentGraph);
            AssetDatabase.SaveAssets();
        }
    }
}