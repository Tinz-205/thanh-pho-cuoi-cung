using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace MapGen.Pattern {
    [CreateAssetMenu(fileName = "PatternRegistry", menuName = "MapGen/Pattern Registry")]
    public class PatternRegistry : ScriptableObject {
        public List<PatternData> patterns;
        public List<PatternData> GetPatternsOfType(PatternType type) {
            return patterns.Where(p => p.type == type).ToList();
        }

        public PatternData GetRandomPattern(PatternType type) {
            var validPatterns = GetPatternsOfType(type);
            if (validPatterns.Count == 0) {
                return null;
            }
            return validPatterns[Random.Range(0, validPatterns.Count)];
        }
    }
}