using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;
using UnityEditor;
using MapGen.Graph;
using MapGen.Pattern;

namespace MapGen.Editor {
    public class LevelGraphView : GraphView {
        public LevelGraphView() {
            this.AddManipulator(new ContentZoomer());
            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());

            var grid = new GridBackground();
            Insert(0, grid);
            grid.StretchToParentSize();

            BuildContextualMenu();
        }

        private LevelGraph _graph;

        private void BuildContextualMenu() {
            var menu = new ContextualMenuManipulator((menuBuilder) => {
                menuBuilder.menu.AppendAction("Create Node", (action) => {
                    CreateNode(PatternType.Combat, action.eventInfo.localMousePosition);
                });
            });
            this.AddManipulator(menu);
        }

        private void CreateNode(PatternType type, Vector2 position) {
            if (_graph == null) return;

            var nodeData = new GraphNode(GUID.Generate().ToString(), type, position);
            _graph.nodes.Add(nodeData);

            var nodeView = new PatternNode(nodeData);
            AddElement(nodeView);
        }

        public void PopulateView(LevelGraph graph) {
            _graph = graph;
            graphViewChanged -= OnGraphViewChanged;
            DeleteElements(graphElements);
            graphViewChanged += OnGraphViewChanged;

            foreach (var nodeData in _graph.nodes) {
                var nodeView = new PatternNode(nodeData);
                AddElement(nodeView);
            }

            foreach (var edgeData in _graph.edges) {
                var fromNodeView = FindNodeView(edgeData.fromNodeId);
                var toNodeView = FindNodeView(edgeData.toNodeId);

                var fromPort = FindPort(fromNodeView, edgeData.fromDirection);
                var toPort = FindPort(toNodeView, edgeData.toDirection);

                if (fromPort != null && toPort != null) {
                    var edge = fromPort.ConnectTo(toPort);
                    AddElement(edge);
                }
            }
        }
        
        private PatternNode FindNodeView(string nodeId) {
            return GetNodeByGuid(nodeId) as PatternNode;
        }

        private Port FindPort(PatternNode node, ConnectorDirection direction) {
            var allPorts = node.inputContainer.Children().Concat(node.outputContainer.Children());
            
            return allPorts
                .OfType<Port>()
                .FirstOrDefault(p => p.userData is ConnectorDirection dir && dir == direction);
        }

        private GraphViewChange OnGraphViewChanged(GraphViewChange graphViewChange) {
            if (graphViewChange.elementsToRemove != null) {
                foreach (var element in graphViewChange.elementsToRemove) {
                    if (element is PatternNode nodeView) {
                        _graph.nodes.Remove(nodeView.nodeData);
                    }

                    if (element is Edge edge) {
                        var fromNode = edge.output.node as PatternNode;
                        var toNode = edge.input.node as PatternNode;
                        var fromDir = (ConnectorDirection)edge.output.userData;
                        var toDir = (ConnectorDirection)edge.input.userData;

                        var edgeToRemove = _graph.edges.FirstOrDefault(x =>
                            x.fromNodeId == fromNode.nodeData.nodeId &&
                            x.toNodeId == toNode.nodeData.nodeId &&
                            x.fromDirection == fromDir &&
                            x.toDirection == toDir
                        );
                        if (edgeToRemove != null) {
                            _graph.edges.Remove(edgeToRemove);
                        }
                    }
                }
            }

            if (graphViewChange.edgesToCreate != null) {
                foreach (var edge in graphViewChange.edgesToCreate) {
                    var fromNode = edge.output.node as PatternNode;
                    var toNode = edge.input.node as PatternNode;
                    var fromDir = (ConnectorDirection)edge.output.userData;
                    var toDir = (ConnectorDirection)edge.input.userData;
                    _graph.edges.Add(new GraphEdge(fromNode.nodeData.nodeId, fromDir, toNode.nodeData.nodeId, toDir));
                }
            }

            return graphViewChange;
        }
        
        public void SaveChanges(LevelGraph graph) {
            foreach (var nodeView in nodes.Cast<PatternNode>()) {
                var nodeData = graph.nodes.First(n => n.nodeId == nodeView.nodeData.nodeId);
                nodeData.editorPosition = nodeView.GetPosition().position;
            }
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter) {
            var compatiblePorts = new List<Port>();
            ports.ForEach((port) => {
                if (startPort != port && startPort.node != port.node) {
                    compatiblePorts.Add(port);
                }
            });
            return compatiblePorts;
        }
    }
}