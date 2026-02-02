using UnityEditor;
using UnityEngine;

//[CustomPropertyDrawer(typeof(Dialog))]
public class DialogPropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        // Get the referenced object
        Object dialogObj = property.objectReferenceValue;

        if (dialogObj != null)
        {
            Dialog dialog = dialogObj as Dialog;
            string preview = "";

            if (dialog != null && dialog.lines != null && dialog.lines.Length > 0)
            {
                preview = dialog.lines[0].text; // First line
                if (preview.Length > 30)
                    preview = preview[..30] + "..."; // truncate
            }

            EditorGUI.ObjectField(position, label.text + " (" + preview + ")", dialogObj, typeof(Dialog), true);
        }
        else
        {
            EditorGUI.ObjectField(position, label, null, typeof(Dialog), true);
        }

        EditorGUI.EndProperty();
    }
}
