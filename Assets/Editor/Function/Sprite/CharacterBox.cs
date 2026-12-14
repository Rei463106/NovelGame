using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace NovelEditer
{
    public class CharacterBox
    {
        private StateWindow _stWindow;
        private string _name;
        private float _lineHeight = EditorGUIUtility.singleLineHeight;
        private const int _buttonWidth = 200;
        private List<FaceGraphic> _spList = new();
        private int _column;
        private bool _isOpen;

        public bool IsOpen => _isOpen;
        public Character Character => new Character(_name);
        public IReadOnlyList<FaceGraphic> FaceGraphicList => _spList;

        public CharacterBox(Character chr, int column)
        {
            _name = chr._name;
            _column = column;
        }

        public void Inside(Rect rect)
        {
            Rect buttonRect = new(rect.x + 220, rect.y, 30, _lineHeight);
            Rect labelRect = new(rect.x, rect.y, _buttonWidth, _lineHeight);

            _name = EditorGUI.TextField(labelRect, _name);

            if (GUI.Button(buttonRect, "+") && _stWindow == null)
            {
                EditorApplication.delayCall = null;

                EditorApplication.delayCall += () =>
                {
                    _stWindow = new(name =>
                    {
                        _spList.Add(new(sprite =>
                            _spList.RemoveAt(_spList.IndexOf(sprite)), name));
                        _stWindow = null;
                    }, () => _stWindow = null);

                    _stWindow.WindowDisplay();
                };
            }

            Rect foldRect = new(rect.x, rect.y + _lineHeight, _buttonWidth, _lineHeight);
            _isOpen = EditorGUI.Foldout(foldRect, _isOpen, "画像設定", true);

            if (_isOpen)
                for (int i = 0; i < _spList.Count; i++)
                {
                    var l = i / _column;
                    var c = i % _column;
                    var ySpace = (rect.height - foldRect.height) / Line(_column) * l;
                    var xSpace = rect.width / _column * c;
                    Rect myRect = new(rect.x + xSpace, foldRect.y + foldRect.height + ySpace, rect.width / _column - 10, (rect.height - foldRect.height) / Line(_column) - _lineHeight + 1.5f);
                    _spList[i].DrawBox(myRect);
                }
        }


        public int Line(int column)
        {
            int line = (_spList.Count + column - 1) / column;
            return line;
        } //何行分あるか返す(向こうで拡張するため)
    }

    public class StateWindow : IWindow
    {
        private WindowMaker<StateWindow> _stWindow = new();
        private string _name;
        private Action<string> CloseAction;
        private Action DestroyAction;

        public StateWindow(Action<string> cAction, Action dAction)
        {
            CloseAction = cAction;
            DestroyAction = dAction;
        }

        public void WindowDisplay() => _stWindow.SetWindow(this, "StateWindow", "ShowModal", Type.EmptyTypes);

        public void Display()
        {
            EditorGUILayout.LabelField("状態を入力してください");
            EditorGUILayout.LabelField("(後からでも変更できます)");
            _name = EditorGUILayout.TextField(_name);

            if (GUILayout.Button("決定"))
            {
                var a = CloseAction;

                CloseAction = null;
                _stWindow.DestroyWindow();

                a?.Invoke(_name);
            }
        }

        public void Destroy() => DestroyAction?.Invoke();
    }
}






