using UnityEngine;
using System.Collections.Generic;

namespace MapGen.Graph {
    [CreateAssetMenu(fileName = "New LevelGraph", menuName = "MapGen/Level Graph")]
    public class LevelGraph : ScriptableObject {
        public List<GraphNode> nodes = new();
        public List<GraphEdge> edges = new();
    }
}