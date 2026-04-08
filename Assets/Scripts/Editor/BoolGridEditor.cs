using UnityEditor;
using UnityEngine;

namespace SR_MXM
{
    [CustomEditor(typeof(SO_RoomInfo))]
    public class GridDataEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            SO_RoomInfo data = (SO_RoomInfo)target;

            // Dibuja todos los campos normales del ScriptableObject
            DrawDefaultInspector();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Cuadrícula", EditorStyles.boldLabel);

            if (data.grid == null)
            {
                data.grid = new BoolGrid();
                data.grid.Init();
            }

            data.grid.Init();

            // Dibujar la cuadrícula
            for (int y = 0; y < data.grid.height; y++)
            {
                EditorGUILayout.BeginHorizontal();
                for (int x = 0; x < data.grid.width; x++)
                {
                    int index = y * data.grid.width + x;
                    data.grid.cells[index] =
                        EditorGUILayout.Toggle(data.grid.cells[index], GUILayout.Width(20));
                }
                EditorGUILayout.EndHorizontal();
            }

            if (GUI.changed)
                EditorUtility.SetDirty(data);
        }
    }
}