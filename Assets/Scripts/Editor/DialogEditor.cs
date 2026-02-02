using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[CustomEditor(typeof(Dialog))]
public class DialogEditor : Editor
{
    private ReorderableList lines;

    private readonly int NUM_FIELDS_PER_DIALOG_LINE = 6;

    public void OnEnable()
    {
        lines = new ReorderableList(
            serializedObject,
            elements: serializedObject.FindProperty("lines"),
            draggable: true,
            displayHeader: true,
            displayAddButton: true,
            displayRemoveButton: true
        );

        lines.elementHeightCallback = (index) =>
        {
            SerializedProperty element = lines.serializedProperty.GetArrayElementAtIndex(index);
            bool isExpanded = element.isExpanded;

            if (isExpanded)
            {
                // Height for foldout header + fields with, plus vertical padding, plus bottom margin
                return EditorGUIUtility.singleLineHeight * (NUM_FIELDS_PER_DIALOG_LINE + 1) + EditorGUIUtility.standardVerticalSpacing * (NUM_FIELDS_PER_DIALOG_LINE + 1) + 4;
            }
            else
            {
                // Height for collapsed foldout (just header + bottom margin)
                return EditorGUIUtility.singleLineHeight + 4;
            }
        };

        lines.drawElementCallback = (rect, index, isActive, isFocused) =>
        {
            float lineHeight = EditorGUIUtility.singleLineHeight;
            // dialog line at `index`
            SerializedProperty element = lines.serializedProperty.GetArrayElementAtIndex(index);
            // lines get a bit cut off without this
            rect.y += 2;

            // Get properties for the dialog line
            SerializedProperty textProp = element.FindPropertyRelative("text");
            SerializedProperty speakerProp = element.FindPropertyRelative("speaker");
            SerializedProperty durationProp = element.FindPropertyRelative("duration");
            SerializedProperty audioClipProp = element.FindPropertyRelative("audioClip");

            bool isSkipLine = speakerProp.enumValueIndex == (int)DialogSpeaker.SkipLine;

            // If speaker is SkipLine, clear audio clip and text
            if (isSkipLine && audioClipProp.objectReferenceValue != null)
            {
                audioClipProp.objectReferenceValue = null;
                textProp.stringValue = "";
            }

            string dialogText = textProp.stringValue;
            string headerText;
            if (isSkipLine)
            {
                headerText = $"[Wait {durationProp.floatValue} seconds]";
            }
            else
            {
                headerText = string.IsNullOrEmpty(dialogText) ? "(empty)" : dialogText;
            }

            // Draw foldout with offset to avoid overlapping with reorder handle
            const float reorderHandleWidth = 10f;
            const float foldoutToggleWidth = 12f;

            // Draw the foldout toggle
            Rect toggleRect = new(
                x: rect.x + reorderHandleWidth,
                y: rect.y,
                width: foldoutToggleWidth,
                height: lineHeight
            );
            element.isExpanded = EditorGUI.Toggle(toggleRect, element.isExpanded, EditorStyles.foldout);

            Rect headerRect = new(
                // start to right of reorder handle and foldout toggle
                x: rect.x + reorderHandleWidth + foldoutToggleWidth,
                y: rect.y,
                width: rect.width - reorderHandleWidth - foldoutToggleWidth,
                height: lineHeight
            );
            GUIStyle labelStyle = new(EditorStyles.label) { clipping = TextClipping.Ellipsis };
            // allow clicking the header to toggle the foldout
            if (GUI.Button(headerRect, headerText, labelStyle))
            {
                element.isExpanded = !element.isExpanded;
            }

            if (element.isExpanded)
            {
                EditorGUI.indentLevel++;
                float yOffset = rect.y + lineHeight + EditorGUIUtility.standardVerticalSpacing;
                float spacing = EditorGUIUtility.standardVerticalSpacing;

                // Text field
                EditorGUI.BeginDisabledGroup(isSkipLine);
                Rect textRect = new(rect.x, yOffset, rect.width, lineHeight);
                EditorGUI.PropertyField(textRect, textProp, new GUIContent("Text"));
                EditorGUI.EndDisabledGroup();
                yOffset += lineHeight + spacing;

                // Speaker field
                Rect speakerRect = new(rect.x, yOffset, rect.width, lineHeight);
                EditorGUI.PropertyField(speakerRect, speakerProp, new GUIContent("Speaker"));
                yOffset += lineHeight + spacing;

                // Audio Clip field
                EditorGUI.BeginDisabledGroup(isSkipLine);
                Rect audioRect = new(rect.x, yOffset, rect.width, lineHeight);
                EditorGUI.PropertyField(audioRect, audioClipProp, new GUIContent("Audio Clip"));
                EditorGUI.EndDisabledGroup();
                yOffset += lineHeight + spacing;

                // Duration field
                bool hasAudioClip = audioClipProp.objectReferenceValue != null;
                EditorGUI.BeginDisabledGroup(hasAudioClip && !isSkipLine);
                Rect durationRect = new(rect.x, yOffset, rect.width, lineHeight);
                EditorGUI.PropertyField(durationRect, durationProp, new GUIContent("Duration"));
                EditorGUI.EndDisabledGroup();
                yOffset += lineHeight + spacing;

                // Finished Signal field
                SerializedProperty finishedSignalProp = element.FindPropertyRelative("finishedSignal");
                if (finishedSignalProp != null)
                {
                    Rect signalRect = new(rect.x, yOffset, rect.width, lineHeight);
                    EditorGUI.PropertyField(signalRect, finishedSignalProp, new GUIContent("Finished Signal"));
                    yOffset += lineHeight + spacing;
                }

                // Skip If Something Is Playing field
                SerializedProperty skipIfPlayingProp = element.FindPropertyRelative("skipIfSomethingIsPlaying");
                if (skipIfPlayingProp != null)
                {
                    Rect skipIfPlayingRect = new(rect.x, yOffset, rect.width, lineHeight);
                    EditorGUI.PropertyField(skipIfPlayingRect, skipIfPlayingProp, new GUIContent("Skip if something is playing"));
                }

                EditorGUI.indentLevel--;
            }
        };

        lines.drawHeaderCallback = rect =>
        {
            EditorGUI.LabelField(rect, "Dialog Lines");
        };

        lines.onAddDropdownCallback = (buttonRect, list) =>
        {
            GenericMenu menu = new();
            menu.AddItem(new GUIContent("Paste lines"), false, PasteFromClipboard);
            menu.AddItem(new GUIContent("Add Empty Line"), false, () =>
            {
                list.serializedProperty.arraySize++;
                serializedObject.ApplyModifiedProperties();
            });
            menu.ShowAsContext();
        };
    }

    void PasteFromClipboard()
    {
        string clipboard = EditorGUIUtility.systemCopyBuffer;
        string[] clipboardLines = clipboard.Split('\n');

        foreach (string line in clipboardLines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // Increase array size
            int newIndex = lines.serializedProperty.arraySize;
            lines.serializedProperty.arraySize++;
            serializedObject.ApplyModifiedProperties(); // apply immediately so the array grows

            SerializedProperty newElement = lines.serializedProperty.GetArrayElementAtIndex(newIndex);

            newElement.FindPropertyRelative("text").stringValue = line;
            newElement.FindPropertyRelative("duration").floatValue = Mathf.Floor(line.Split(' ').Length * 0.3f) + 2f;
            newElement.FindPropertyRelative("speaker").enumValueIndex = (int)DialogSpeaker.Assistant;
            newElement.FindPropertyRelative("audioClip").objectReferenceValue = null;
            newElement.FindPropertyRelative("finishedSignal").objectReferenceValue = null;
            newElement.FindPropertyRelative("skipIfSomethingIsPlaying").boolValue = false;
        }

        serializedObject.ApplyModifiedProperties();
    }


    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // Draw the interruptable boolean field above the lines editor
        EditorGUILayout.PropertyField(serializedObject.FindProperty("interruptable"), new GUIContent("Interruptable"));

        lines.DoLayoutList();
        serializedObject.ApplyModifiedProperties();
    }
}