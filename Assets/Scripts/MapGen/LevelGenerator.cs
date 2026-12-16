using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using MapGen.Graph;
using MapGen.Pattern;

namespace MapGen {
    public class PlacedPatternInfo {
        public Vector2Int gridPosition;
        public PatternData patternData;
        public GameObject instance;
    }

    public class LevelGenerator : MonoBehaviour {
        private const int MaxAttempts = 30;

        public LevelGraph levelGraph;
        public PatternRegistry patternRegistry;
        public Transform mapContainer;

        private Dictionary<string, int> _nodeWeights = new();
        private Dictionary<string, PlacedPatternInfo> _placedPatterns = new();

        void Awake() {
            Generate();
        }

        [ContextMenu("Generate Level")]
        public void Generate() {
            if (levelGraph == null || patternRegistry == null) {
                Debug.LogError("LevelGraph hoặc PatternRegistry chưa được gán!");
                return;
            }

            // Xếp phòng là ngẫu nhiên nên có thể bị kẹt; thử lại thay vì để lại bản đồ dở dang.
            for (int attempt = 1; attempt <= MaxAttempts; attempt++) {
                if (TryGenerate()) return;
            }

            Debug.LogError($"Không sinh được bản đồ sau {MaxAttempts} lần thử, hãy kiểm tra LevelGraph.", this);
        }

        bool TryGenerate() {
            ClearMap();
            CalculateWeights();
            if (_nodeWeights.Count == 0) return false;

            foreach (var node in levelGraph.nodes.Where(n => _nodeWeights.ContainsKey(n.nodeId)).OrderBy(n => _nodeWeights[n.nodeId])) {
                if (!PlaceNode(node)) return false;
            }
            return true;
        }

        void CalculateWeights() {
            _nodeWeights.Clear();
            var startNode = levelGraph.nodes.FirstOrDefault(n => n.requiredType == PatternType.Start);
            if (startNode == null) {
                Debug.LogError("Không tìm thấy StartNode trong LevelGraph!");
                return;
            }

            Queue<string> queue = new Queue<string>();
            queue.Enqueue(startNode.nodeId);
            _nodeWeights[startNode.nodeId] = 0;

            while (queue.Count > 0) {
                var currentNodeId = queue.Dequeue();
                var currentWeight = _nodeWeights[currentNodeId];

                var neighbors = levelGraph.edges
                    .Where(e => e.fromNodeId == currentNodeId || e.toNodeId == currentNodeId)
                    .Select(e => e.fromNodeId == currentNodeId ? e.toNodeId : e.fromNodeId);

                foreach (var neighborId in neighbors) {
                    if (!_nodeWeights.ContainsKey(neighborId)) {
                        _nodeWeights[neighborId] = currentWeight + 1;
                        queue.Enqueue(neighborId);
                    }
                }
            }
        }

        bool PlaceNode(GraphNode nodeToPlace) {
            if (_nodeWeights[nodeToPlace.nodeId] == 0) {
                var candidates = patternRegistry.GetPatternsOfType(PatternType.Start);
                if (candidates.Count == 0) return false;

                var chosenPattern = candidates[Random.Range(0, candidates.Count)];
                InstantiatePattern(nodeToPlace.nodeId, chosenPattern, Vector2Int.zero);
                return true;
            }

            var parentEdge = levelGraph.edges.First(e =>
                (e.toNodeId == nodeToPlace.nodeId && _placedPatterns.ContainsKey(e.fromNodeId)) ||
                (e.fromNodeId == nodeToPlace.nodeId && _placedPatterns.ContainsKey(e.toNodeId))
            );

            bool parentIsFrom = _placedPatterns.ContainsKey(parentEdge.fromNodeId);
            var parentNodeId = parentIsFrom ? parentEdge.fromNodeId : parentEdge.toNodeId;
            var parentPlacedInfo = _placedPatterns[parentNodeId];
            var parentConnectorDir = parentIsFrom ? parentEdge.fromDirection : parentEdge.toDirection;
            var requiredConnectorDir = GetOppositeDirection(parentConnectorDir);

            var requiredDirections = new HashSet<ConnectorDirection>();
            var allEdgesForNode = levelGraph.edges.Where(e => e.fromNodeId == nodeToPlace.nodeId || e.toNodeId == nodeToPlace.nodeId);
            foreach (var edge in allEdgesForNode) {
                requiredDirections.Add(edge.fromNodeId == nodeToPlace.nodeId ? edge.fromDirection : edge.toDirection);
            }

            var validPatterns = FindMatchingPatterns(nodeToPlace.requiredType, requiredDirections);
            if (validPatterns.Count == 0) {
                Debug.LogWarning($"Không tìm thấy pattern nào cho node {nodeToPlace.nodeId} với các hướng {string.Join(",", requiredDirections)}");
                return false;
            }

            validPatterns = validPatterns.OrderBy(a => Random.value).ToList();
            foreach (var candidatePattern in validPatterns) {
                var parentConnector = parentPlacedInfo.patternData.connectors.First(c => c.direction == parentConnectorDir);
                var candidateConnector = candidatePattern.connectors.First(c => c.direction == requiredConnectorDir);

                Vector2Int candidatePos = parentPlacedInfo.gridPosition + parentConnector.position - candidateConnector.position + GetOffset(parentConnectorDir);

                if (!IsOverlapping(candidatePattern, candidatePos)) {
                    InstantiatePattern(nodeToPlace.nodeId, candidatePattern, candidatePos);
                    return true;
                }
            }

            return false;
        }

        List<PatternData> FindMatchingPatterns(PatternType type, HashSet<ConnectorDirection> requiredDirs) {
            var candidates = new List<PatternData>();
            foreach (var pattern in patternRegistry.GetPatternsOfType(type)) {
                if (pattern.connectors.Count != requiredDirs.Count) continue;

                var patternDirs = pattern.connectors.Select(c => c.direction).ToHashSet();
                if (patternDirs.SetEquals(requiredDirs)) {
                    candidates.Add(pattern);
                }
            }
            return candidates;
        }

        bool IsOverlapping(PatternData pattern, Vector2Int position) {
            Rect newRect = new Rect(position, pattern.size);
            foreach (var placed in _placedPatterns.Values) {
                Rect placedRect = new Rect(placed.gridPosition, placed.patternData.size);
                if (placedRect.Overlaps(newRect)) {
                    return true;
                }
            }
            return false;
        }

        void InstantiatePattern(string nodeId, PatternData pattern, Vector2Int gridPosition) {
            var instance = Instantiate(pattern.gameObject, (Vector3)(Vector2)gridPosition, Quaternion.identity, mapContainer);
            var info = new PlacedPatternInfo {
                gridPosition = gridPosition,
                patternData = pattern,
                instance = instance
            };
            _placedPatterns.Add(nodeId, info);
        }

        ConnectorDirection GetOppositeDirection(ConnectorDirection dir) {
            switch (dir) {
                case ConnectorDirection.Up: return ConnectorDirection.Down;
                case ConnectorDirection.Down: return ConnectorDirection.Up;
                case ConnectorDirection.Left: return ConnectorDirection.Right;
                case ConnectorDirection.Right: return ConnectorDirection.Left;
                default: throw new System.ArgumentOutOfRangeException();
            }
        }

        [ContextMenu("Clear Map")]
        void ClearMap() {
            _placedPatterns.Clear();
            _nodeWeights.Clear();
            if (mapContainer == null) return;
            for (int i = mapContainer.childCount - 1; i >= 0; i--) {
                DestroyImmediate(mapContainer.GetChild(i).gameObject);
            }
        }

        Vector2Int GetOffset(ConnectorDirection direction) {
            switch (direction) {
                case ConnectorDirection.Up:    return new Vector2Int(0, 1);
                case ConnectorDirection.Down:  return new Vector2Int(0, -1);
                case ConnectorDirection.Left:  return new Vector2Int(-1, 0);
                case ConnectorDirection.Right: return new Vector2Int(1, 0);
                default: return Vector2Int.zero;
            }
        }
    }
}