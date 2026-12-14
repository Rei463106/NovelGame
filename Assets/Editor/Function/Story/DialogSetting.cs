using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace NovelEditer
{
    /// <summary>
    /// セリフの1要素ずつを設定する用
    /// </summary>
    public class DialogSetting
    {
        private bool _isOpen;
        private float _lineHeight = EditorGUIUtility.singleLineHeight;
        private string _dialog;
        private List<IStoryAction> _stfList = new();
        private GenericMenu _genMenu = new();

        public string Dialog => _dialog;
        public IReadOnlyList<IStoryAction> STFList => _stfList;

        public DialogSetting(string dialog) => _dialog = dialog;

        //高さを返しつつ…
        public void DispalyElement(Rect rect)
        {
            Rect buttonRect = new(rect.x, rect.y, 20, _lineHeight);
            Rect textRect = new(rect.x + buttonRect.width, rect.y, 200, _lineHeight);
            Rect foldRect = new(rect.x, rect.y + _lineHeight, 100, _lineHeight);
            Rect addRect = new(rect.x + foldRect.width, rect.y + _lineHeight, 50, _lineHeight);

            GUI.Button(buttonRect, "-");
            _dialog = EditorGUI.TextField(textRect, _dialog);
            _isOpen = EditorGUI.Foldout(foldRect, _isOpen, "Actions");

            if (GUI.Button(addRect, "+"))
                DisplayFoldMenu();

            if (_isOpen)
            {
                float count = 0;

                for (int i = 0; i < _stfList.Count; i++)
                {
                    //表示メソッド
                    Rect handOverRect = new(rect.x, rect.y + _lineHeight * 2 + count, rect.width, _stfList[i].MyHeight);
                    _stfList[i].DisplayInside(handOverRect);
                    count += _stfList[i].MyHeight;
                }
            }
        }

        public float ContentCount()
        {
            if (_isOpen)
            {
                float count = 0;
                foreach (var stf in _stfList)
                    count += stf.MyHeight;

                if (count > 0)
                    return count + _lineHeight;
                else
                    return _lineHeight * 2;
            }

            return _lineHeight * 2;
        }

        private void AddList(Type type)
        {
            IStoryAction function = Activator.CreateInstance(type) as IStoryAction;
            _stfList.Add(function);
        }

        private void DisplayFoldMenu()
        {
            foreach (var type in TypeCache.GetTypesDerivedFrom<IStoryAction>())
            {
                if (type.IsAbstract || type.ContainsGenericParameters)
                    continue;

                _genMenu = new();
                _genMenu.AddItem(new(type.Name), false, () => AddList(type));
            }

            _genMenu.ShowAsContext();
        }
    }
}

