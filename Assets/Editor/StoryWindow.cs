using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace NovelEditer
{
    public class StoryWindow : EditorWindow
    {
        private static List<StoryBox> _sList = new();
        private ReorderableList _rList;
        private Vector2 _pos;

        public static List<StoryBox> SList => _sList;

        [MenuItem("Novel/SetStory")]
        private static void Open() => GetWindow<StoryWindow>("StoryWindow");

        private void MakeList()
        {
            _rList = new ReorderableList(
              _sList,
              typeof(StoryBox),
              true,
              true,
              true,
              true
          );

            _rList.onRemoveCallback
              = list =>
              {
                  int index = list.index;

                  if (index == -1 || index < _sList.Count)
                  {
                      _sList[index].Dispose();
                      _sList.RemoveAt(index);
                  }
              };

            _rList.drawElementCallback = (rect, index, isActive, isFocused)
                 =>
            {
                var item = _sList[index];
                item.InsideDraw(rect);
            };

            _rList.drawElementBackgroundCallback = (rect, index, isActive, isFocused) =>
            {
                if (_rList.count == 0) return;

                var item = _sList[index];
                item.BackgroundDraw(rect);
            };

            _rList.elementHeight = EditorGUIUtility.singleLineHeight * 4;
        }

        private void OnGUI()
        {
            if (_rList == null)
                MakeList();

            _pos = EditorGUILayout.BeginScrollView(_pos);

            _rList.DoLayoutList();

            EditorGUILayout.EndScrollView();
        }

        private void OnLostFocus()
        {
            foreach (var s in _sList)
                s.PDestroyAction?.Invoke();
        }

        private void OnDestroy()
        {
            foreach (var s in _sList)
                s.PDestroyAction?.Invoke();
        }
    }
}
