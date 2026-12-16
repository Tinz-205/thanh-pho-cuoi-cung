using UnityEngine;

namespace MapGen.Pattern {
    public enum ConnectorDirection { Up, Down, Left, Right }
    [System.Serializable]
    public class PatternConnector {
        public Vector2Int position;
        public ConnectorDirection direction;
    }
}