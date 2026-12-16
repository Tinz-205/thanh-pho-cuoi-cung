using UnityEngine;
using System.Collections.Generic;

namespace MapGen.Pattern {
    public enum PatternType { Start, Combat, Treasure, Boss, Exit, Connector }
    public class PatternData : MonoBehaviour {
        [Header("Pattern Metadata")]
        public PatternType type;
        public Vector2Int size;

        [Header("Connector")]
        public List<PatternConnector> connectors = new();

        void OnDrawGizmos() {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position + new Vector3(size.x / 2f, size.y / 2f, 0), new Vector3(size.x, size.y, 1));

            foreach (var connector in connectors) {
                Gizmos.color = Color.red;
                Vector3 connectorWorldPos = transform.position + new Vector3(connector.position.x + 0.5f, connector.position.y + 0.5f, 0);
                Gizmos.DrawSphere(connectorWorldPos, 0.5f);
            }
        }
    }
}