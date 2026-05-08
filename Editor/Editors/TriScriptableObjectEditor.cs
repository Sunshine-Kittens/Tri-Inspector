using UnityEditor;
using UnityEngine;

#if !TRI_INSPECTOR_DISABLE_DEFAULT_EDITOR
namespace TriInspector.Editors
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(ScriptableObject), editorForChildClasses: true, isFallback = true)]
    internal sealed class TriScriptableObjectEditor : TriEditor
    {
    }
}
#endif