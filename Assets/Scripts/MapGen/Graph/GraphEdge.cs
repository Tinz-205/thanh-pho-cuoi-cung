using MapGen.Pattern;

namespace MapGen.Graph {
    [System.Serializable]
    public class GraphEdge {
        public string fromNodeId;
        public ConnectorDirection fromDirection;
        public string toNodeId;
        public ConnectorDirection toDirection;

        public GraphEdge(string from, ConnectorDirection fromDir, string to, ConnectorDirection toDir) {
            fromNodeId = from;
            fromDirection = fromDir;
            toNodeId = to;
            toDirection = toDir;
        }
    }
}