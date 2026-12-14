using System;
using UnityEditor;
using UnityEngine;

namespace NovelEditer
{
    /// <summary>
    /// ストーリーの表示用
    /// </summary>
    public class StoryBox
    {
        private WindowMaker<Story> _wMaker = new();
        private Story _myStory = new();
        private float _lineHeight = EditorGUIUtility.singleLineHeight;
        private const int _buttonWidth = 200;
        private string _title = "New Story";
        private bool _editing;

        private GUIStyle _labelStyle = new(EditorStyles.label)
        {
            fontSize = 25,
            alignment = TextAnchor.MiddleLeft
        };

        private GUIStyle _textFieldStyle = new(EditorStyles.textField)
        {
            fontSize = 25,
            alignment = TextAnchor.MiddleLeft
        };

        private event Action DestroyAction;

        public Action PDestroyAction
        {
            get { return DestroyAction; }
        }

        public string Title => _title;

        public Story PStory => _myStory;

        public StoryBox() => DestroyAction += OnDestroy;

        public void InsideDraw(Rect rect)
        {
            Rect titleRect = new Rect(rect.x - 10, rect.y + _lineHeight * 1.5f, _buttonWidth, _lineHeight * 2);//(左端、上端、横幅、縦幅)
            Rect editTitleRect = new Rect(rect.x - 10, rect.y + _lineHeight * 1.5f, _buttonWidth - 50, _lineHeight * 2);

            if (!_editing)
                EditorGUI.LabelField(titleRect, _title, _labelStyle);
            else
                _title = EditorGUI.TextField(editTitleRect, _title, _textFieldStyle);

            if ((MouseClick(titleRect, 1)))
                _wMaker.SetWindow(_myStory, "WMake", "Show", Type.EmptyTypes);
            if (MouseClick(titleRect, 2))
                _editing = true;
            if (OutOfBoundsClick(titleRect))
                _editing = false;
        }

        public void BackgroundDraw(Rect rect)
        {
            Rect backRect = new Rect(rect.x, rect.y + _lineHeight, _buttonWidth, _lineHeight * 3);
            EditorGUI.DrawRect(backRect, Color.gray);

            Handles.color = Color.white;
            Handles.DrawSolidRectangleWithOutline(
                backRect,
                Color.clear,
                Color.black
            );
        }

        public void Dispose()
        {
            _wMaker.DestroyWindow();
            DestroyAction -= OnDestroy;
            _myStory.RemoveAction();
        }

        private bool OutOfBoundsClick(Rect rect)
        {
            Event e = Event.current;

            return e.type == EventType.MouseDown &&
                e.button == 0 &&
                !rect.Contains(e.mousePosition);
        }

        private bool MouseInside(Rect rect, bool isEdit)
        {
            Event e = Event.current;

            return rect.Contains(e.mousePosition) && !isEdit;
        }

        private bool MouseClick(Rect rect, int count)
        {
            Event e = Event.current;

            return e.type == EventType.MouseDown &&
                e.button == 0 &&
                e.clickCount == count &&
                rect.Contains(e.mousePosition);
        }

        private void OnDestroy() => _editing = false;
    }
}
