using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace NovelEditer
{
    public class Story : IWindow
    {
        private List<IStorySkill> _elementList = new();
        private List<IStoryContents> _contentsList = new();
        private ReorderableList _rList;
        private GenericMenu _genMenu = new();
        private Vector2 _pos;

        public IReadOnlyList<IStoryContents> ContentsList => _contentsList;

        public Story()
        {
            foreach (var type in TypeCache.GetTypesDerivedFrom<IStorySkill>())
            {
                if (type.IsAbstract || type.ContainsGenericParameters)
                    continue;

                IStorySkill function = Activator.CreateInstance(type) as IStorySkill;
                _elementList.Add(function);
                function.HandlerAddAction += AddContents;
            }
        }

        public void RemoveAction()
        {
            foreach (var e in _elementList)
                e.HandlerAddAction -= AddContents;
        }

        public void Destroy() { }//特に新しく作り直す必要は無いので、良い

        public void Display()
        {
            if (_rList == null)
                MakeList();

            _pos = EditorGUILayout.BeginScrollView(_pos);

            if (GUILayout.Button("…"))
                DisplayFoldMenu();
            _rList.DoLayoutList();

            EditorGUILayout.EndScrollView();
        }

        private void MakeList()
        {
            _rList = new(
                    _contentsList,
              typeof(IStoryContents),
              true,
              true,
              false,
              false
                );

            _rList.drawElementCallback = (rect, index, isActive, isFocused) =>
            {
                _contentsList[index].DisplayInside(rect);
            };

            _rList.elementHeightCallback = (index) =>
            {
                return _contentsList[index].MyHeight;
            };
        }

        private void DisplayFoldMenu()
        {
            foreach (var type in TypeCache.GetTypesDerivedFrom<IStorySkill>())
            {
                if (type.IsAbstract || type.ContainsGenericParameters)
                    continue;

                _genMenu = new();
                _genMenu.AddItem(new(type.Name), false, () => ExecuteSkill(type));
            }

            _genMenu.ShowAsContext();
        }

        private void ExecuteSkill(Type type)
        {
            IStorySkill skill = _elementList.FirstOrDefault(x => x.GetType() == type);

            if (skill == null)
                return;

            skill.PushExecute();
        }

        private void AddContents(IStoryContents contents) => _contentsList.Add(contents);
    }
}


