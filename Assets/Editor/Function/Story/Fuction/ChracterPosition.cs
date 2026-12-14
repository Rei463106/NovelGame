
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace NovelEditer
{
    public class ChracterPosition : IStoryAction
    {
        private int _selectIndex;
        private float _lineHeight = EditorGUIUtility.singleLineHeight;
        private float _pos;

        public float MyHeight => _lineHeight * 2;

        public void DisplayInside(Rect rect)
        {
            Rect charaRect = new(rect.x, rect.y, 100, _lineHeight);
            Rect t1Rect = new(charaRect.xMax, rect.y, 20, _lineHeight);
            Rect sliderRect = new(t1Rect.xMax, rect.y, 100, _lineHeight);
            Rect t2Rect = new(sliderRect.xMax, rect.y, 100, _lineHeight);

            if (CharacterNameList().ToArray().Length > 0)
                _selectIndex = EditorGUI.Popup(charaRect, _selectIndex, CharacterNameList().ToArray());

            EditorGUI.LabelField(t1Rect, "が");
            _pos = GUI.HorizontalSlider(sliderRect, _pos, 0f, 1f);
            EditorGUI.LabelField(t2Rect, "にいる。  ");
        }

        public void CallFunction()
        {

        }

        private List<string> CharacterNameList()
        {
            List<string> nameList = new();

            foreach (var c in CharacterWindow.CharaList)
                nameList.Add(c.Character._name);

            return nameList;
        }
    }
}

