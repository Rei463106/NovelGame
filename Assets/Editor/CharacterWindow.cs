using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace NovelEditer
{
    public class CharacterWindow : EditorWindow
    {
        private NameWindow _nWindow;
        private static List<CharacterBox> _sList = new();
        private ReorderableList _rList;
        private Vector2 _pos;
        private const int _boxColumn = 2;
        private const int _boxHeight = 12;

        public static List<CharacterBox> CharaList => _sList;

        [MenuItem("Novel/SetCharacter")]
        private static void Open() => GetWindow<CharacterWindow>("CharacterWindow");

        private void MakeList()
        {
            _rList = new ReorderableList(
            _sList,
            typeof(CharacterBox),
            true,
            true,
            false,
            false
        );

            _rList.drawElementCallback = (rect, index, isActive, isFocused) =>
            {
                var item = _sList[index];
                item.Inside(rect);
            };

            _rList.elementHeightCallback = (index) =>
            {
                if (_sList[index].IsOpen)
                {
                    var l = _sList[index].Line(_boxColumn);

                    return EditorGUIUtility.singleLineHeight * _boxHeight * (l > 0 ? l : 1);
                }

                return EditorGUIUtility.singleLineHeight * 2;

            };//要素ごとに高さを変えたい場合
        }

        private void OnGUI()
        {
            if (GUILayout.Button("+") && _nWindow == null)
            {
                EditorApplication.delayCall += () =>
                {
                    _nWindow = new NameWindow(chr =>
                    {
                        _sList.Add(new CharacterBox(chr, _boxColumn));
                        _nWindow = null;
                    }
                    , () => _nWindow = null);

                    _nWindow.WindowDisplay();
                };
            }

            if (_rList == null)
                MakeList();

            _pos = EditorGUILayout.BeginScrollView(_pos);
            _rList.DoLayoutList();
            EditorGUILayout.EndScrollView();
        }
    }

    public class NameWindow : IWindow
    {
        private string _name;
        private Action<Character> CloseAction;
        private WindowMaker<NameWindow> _wMaker = new();
        private Action DestroyAction;

        public NameWindow(Action<Character> cAction, Action dAction)
        {
            CloseAction = cAction;
            DestroyAction = dAction;
        }

        public void WindowDisplay() => _wMaker.SetWindow(this, "NameWindow", "ShowModal", Type.EmptyTypes);
        public void Destroy()
        {
            DestroyAction.Invoke();
            Debug.Log("実行されました");
        }

        public void Display()
        {
            EditorGUILayout.LabelField("名前を入力してください");
            EditorGUILayout.LabelField("(後からでも変更できます)");
            _name = EditorGUILayout.TextField(_name);

            if (GUILayout.Button("決定"))
            {
                var a = CloseAction;

                CloseAction = null;
                _wMaker.DestroyWindow();

                a?.Invoke(new Character(_name));
            }
        }
    }
}