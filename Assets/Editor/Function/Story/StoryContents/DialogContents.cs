using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace NovelEditer
{
    public class DialogContents : IStoryContents
    {
        private List<DialogSetting> _sebList = new();
        private ReorderableList _rList;
        private float _lineHeight = EditorGUIUtility.singleLineHeight;
        private int _selectIndex;
        private bool _isOpen;

        public float MyHeight => _isOpen ? _rList.GetHeight() + _lineHeight * 2 : _lineHeight * 2;
        public string SpeakerName => CharacterNameList().ToArray().Length > 0 ? CharacterNameList()[_selectIndex] : "none";

        public ContentsWaiter Waiter => new Dialog(_sebList);

        public DialogContents(string dialog)
        {
            foreach (string s in dialog.Split('。'))
                _sebList.Add(new(s));
        }

        public void DisplayInside(Rect rect)
        {
            if (_rList == null)
                MakeList();

            Rect characterNameRect = new(rect.x, rect.y, 100, _lineHeight);
            Rect foldRect = new(rect.x, rect.y + _lineHeight, 100, _lineHeight);
            Rect listRect = new(rect.x, rect.y + _lineHeight * 2, 400, _rList.GetHeight());

            if (CharacterNameList().ToArray().Length > 0)
                _selectIndex = EditorGUI.Popup(characterNameRect, _selectIndex, CharacterNameList().ToArray());

            _isOpen = EditorGUI.Foldout(foldRect, _isOpen, "セリフ");

            if (_isOpen)
                _rList.DoList(listRect);
        }

        private void MakeList()
        {
            _rList = new(
              _sebList,
              typeof(DialogSetting),
              true,
              true,
              false,
              false
          );

            _rList.drawElementCallback = (rect, index, isActive, isFocused) =>
            {
                _sebList[index].DispalyElement(rect);
            };

            _rList.elementHeightCallback = (index) =>
            {
                return _sebList[index].ContentCount();
            };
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

