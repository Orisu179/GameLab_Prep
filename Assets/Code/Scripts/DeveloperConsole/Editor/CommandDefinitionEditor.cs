using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

namespace DeveloperConsole.Editor
{
    [CustomEditor(typeof(CommandDefinition))]
    public sealed class CommandDefinitionEditor : UnityEditor.Editor
    {
        private string dropError;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("commandWord"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("description"));

            var logic = serializedObject.FindProperty("logic");
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Command Logic", EditorStyles.boldLabel);
            var type = logic.managedReferenceValue?.GetType();
            var rect = EditorGUILayout.GetControlRect(false, 44);
            GUI.Box(rect, type == null ? "Drop a logic .cs file here" :
                $"{type.Name}.cs\nDrop a script to replace", EditorStyles.helpBox);

            HandleDrop(rect, logic, type);
            if (!string.IsNullOrEmpty(dropError))
                EditorGUILayout.HelpBox(dropError, MessageType.Warning);

            // A replacement changes the serialized property's child layout.
            logic = serializedObject.FindProperty("logic");
            if (logic.managedReferenceValue == null)
                EditorGUILayout.HelpBox("Assign a serializable ICommandLogic class from the Project window.", MessageType.Info);
            else
                DrawSettings(logic);

            serializedObject.ApplyModifiedProperties();
        }

        private static void DrawSettings(SerializedProperty logic)
        {
            var child = logic.Copy();
            var end = child.GetEndProperty();
            if (!child.NextVisible(true) || SerializedProperty.EqualContents(child, end)) return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Logic Settings", EditorStyles.boldLabel);
            do
            {
                EditorGUILayout.PropertyField(child, true);
            }
            while (child.NextVisible(false) && !SerializedProperty.EqualContents(child, end));
        }

        private void HandleDrop(Rect rect, SerializedProperty logic, Type current)
        {
            var evt = Event.current;
            if (!rect.Contains(evt.mousePosition) ||
                (evt.type != EventType.DragUpdated && evt.type != EventType.DragPerform)) return;

            var items = DragAndDrop.objectReferences;
            var script = items.Length == 1 ? items[0] as MonoScript : null;
            DragAndDrop.visualMode = script != null ? DragAndDropVisualMode.Copy : DragAndDropVisualMode.Rejected;
            if (evt.type == EventType.DragUpdated)
            {
                evt.Use();
                return;
            }

            DragAndDrop.AcceptDrag();
            evt.Use();
            Repaint();
            AssignLogic(script, logic, current);
        }

        private void AssignLogic(MonoScript script, SerializedProperty logic, Type current)
        {
            dropError = null;
            if (script == null)
            {
                dropError = "Drop exactly one C# script.";
                return;
            }

            var next = ResolveLogic(script);
            if (next == null)
            {
                dropError = $"{script.name} must define a concrete [Serializable] runtime class implementing " +
                    "ICommandLogic with a public parameterless constructor. Check the file name and compiler errors.";
                return;
            }

            if (next == current) return;
            if (current != null && !EditorUtility.DisplayDialog("Replace command logic?",
                $"Replacing {current.Name} with {next.Name} resets the logic settings. The command word and description will stay.",
                "Replace", "Cancel")) return;

            try
            {
                // Assign only on a successful drop. SerializedProperty records this change for Undo.
                logic.managedReferenceValue = Activator.CreateInstance(next);
                serializedObject.ApplyModifiedProperties();
                serializedObject.Update();
            }
            catch (Exception error)
            {
                dropError = $"Cannot create {next.Name}. {error.GetBaseException().Message}";
            }
        }

        private static Type ResolveLogic(MonoScript script)
        {
            var path = AssetDatabase.GetAssetPath(script);
            string assembly = Path.GetFileNameWithoutExtension(CompilationPipeline.GetAssemblyNameFromScriptPath(path));
            if (!CompilationPipeline.GetAssemblies(AssembliesType.Player).Any(a => a.name == assembly))
                return null;

            var type = script.GetClass();
            if (type == null)
            {
                // Some plain C# classes have no MonoScript class mapping. Never guess between namespaces.
                var matches = TypeCache.GetTypesDerivedFrom<ICommandLogic>()
                    .Where(t => t.Name == script.name && t.Assembly.GetName().Name == assembly)
                    .Take(2).ToArray();
                if (matches.Length != 1) return null;
                type = matches[0];
            }

            return type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters &&
                type.IsDefined(typeof(SerializableAttribute), false) &&
                typeof(ICommandLogic).IsAssignableFrom(type) && !typeof(UnityEngine.Object).IsAssignableFrom(type) &&
                type.GetConstructor(Type.EmptyTypes) != null ? type : null;
        }
    }
}
