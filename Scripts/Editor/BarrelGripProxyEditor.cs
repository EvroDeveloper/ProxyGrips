#if UNITY_EDITOR
using GripProxy.Grips;
using UnityEditor;
using UnityEngine.UIElements;

namespace GripProxyEditor
{
    [CustomEditor(typeof(BarrelGripProxy))]
    public class BarrelGripProxyEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            root.Add(new IMGUIContainer(() => DrawDefaultInspector()));
            return root;
        }
    }
}
#endif