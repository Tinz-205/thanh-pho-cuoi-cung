using UnityEngine;
using MapGen.Pattern;
using System;

namespace MapGen.Graph {
    [System.Serializable]
    public class GraphNode {
        public string nodeId;
        public PatternType requiredType;
        public Vector2 editorPosition;
        
        public GraphNode(string id, PatternType type, Vector2 pos) {
            nodeId = id;
            requiredType = type;
            editorPosition = pos;
        }
    }
}