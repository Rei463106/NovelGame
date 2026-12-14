using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace NovelEditer
{
    public class DialogSkill : IStorySkill
    {
        private string _text;
        private float _lineHeight = EditorGUIUtility.singleLineHeight;
        private ReorderableList _rList;
        private Vector2 _pos;

        public float MyHeight => _rList.GetHeight();

        private Action<IStoryContents> OnAddAction;

        public event Action<IStoryContents> HandlerAddAction
        {
            add => OnAddAction += value;
            remove => OnAddAction -= value;
        }

        public void PushExecute()
        {
            string path = EditorUtility.OpenFilePanel("ファイルを選択", "", "txt");

            if (!string.IsNullOrEmpty(path))
                _text = File.ReadAllText(path);

            if (_text != null)
            {
                string[] tArray = _text.Split('\n');

                for (int i = 0; i < tArray.Length; i++)
                {
                    IStoryContents box = new DialogContents(tArray[i]);
                    OnAddAction.Invoke(box);
                }
            }
        }
    }
}

