using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using MapGen.Pattern;
using MapGen.Graph;

namespace MapGen.Editor {
    public class PatternNode : Node {
        public GraphNode nodeData;

        public PatternNode(GraphNode data) : base() {
            this.nodeData = data;
            this.title = "Pattern Node";
            this.viewDataKey = data.nodeId;

            style.left = data.editorPosition.x;
            style.top = data.editorPosition.y;

            CreatePorts();
            CreateCustomUI();
        }

        private void CreateCustomUI() {
            var typeDropdown = new EnumField("Type", nodeData.requiredType);
            typeDropdown.RegisterValueChangedCallback(evt => {
                nodeData.requiredType = (PatternType)evt.newValue;
            });
            mainContainer.Add(typeDropdown);
        }

        private void CreatePorts() {
            var portUp = InstantiatePort(Orientation.Vertical, Direction.Input, Port.Capacity.Multi, typeof(float));
            portUp.portName = "Up";
            portUp.userData = ConnectorDirection.Up;
            inputContainer.Add(portUp);

            var portDown = InstantiatePort(Orientation.Vertical, Direction.Output, Port.Capacity.Multi, typeof(float));
            portDown.portName = "Down";
            portDown.userData = ConnectorDirection.Down;
            outputContainer.Add(portDown);

            var portLeft = InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(float));
            portLeft.portName = "Left";
            portLeft.userData = ConnectorDirection.Left;
            inputContainer.Add(portLeft);

            var portRight = InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(float));
            portRight.portName = "Right";
            portRight.userData = ConnectorDirection.Right;
            outputContainer.Add(portRight);
        }
    }
}