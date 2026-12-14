using System.Collections.Generic;
using UnityEditor;

namespace NovelEditer
{
    [CustomEditor(typeof(StorySetting))]
    public class StorySettingEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.LabelField("再生したいストーリーを選んでください");

            // Inspectorの変更を検知
            serializedObject.Update();

            // 選択番号を取得
            SerializedProperty selectIndex = serializedObject.FindProperty("_selectIndex");

            if (StoryWindow.SList.ToArray().Length > 0)
                selectIndex.intValue = EditorGUILayout.Popup(selectIndex.intValue, NameList().ToArray());

            serializedObject.ApplyModifiedProperties();
        }

        private List<string> NameList()
        {
            List<string> nameList = new();

            foreach (var n in StoryWindow.SList)
                nameList.Add(n.Title);

            return nameList;
        }
    }
}

