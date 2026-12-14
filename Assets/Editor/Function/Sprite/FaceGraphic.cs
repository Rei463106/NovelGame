using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace NovelEditer
{
    public class FaceGraphic
    {
        private GUIStyle _transparentButtonStyle = new GUIStyle()
        {
            fontSize = 20,
            alignment = TextAnchor.MiddleCenter,
            normal = new GUIStyleState()
            {
                textColor = Color.white,
                background = null
            },
            hover = new GUIStyleState()
            {
                textColor = Color.yellow,
                background = null
            },
            active = new GUIStyleState()
            {
                textColor = Color.gray,
                background = null
            }
        };

        private Action<FaceGraphic> DestroyAction;
        private string _stateName;
        private Texture2D _stateTex;

        public string State => _stateName;

        public Texture2D StateTex => _stateTex;

        public FaceGraphic(Action<FaceGraphic> detroyAction, string name)
        {
            DestroyAction = detroyAction;
            _stateName = name;
        }

        public void DrawBox(Rect rect)
        {
            float width = rect.width;
            float height = rect.height;

            Rect nameRect = new(5, 5, width - 40, 25);
            Rect pbRect = new(35, 35, 10, 10);
            Rect addRect = new(15, 35, width - 30, height - 45);
            Rect mbRect = new Rect(width - 25, 5, 20, 20);

            GUI.Box(rect, "");

            GUI.BeginGroup(rect);

            _stateName = GUI.TextField(nameRect, _stateName);

            if (_stateTex != null)
                GUI.DrawTexture(addRect, _stateTex, ScaleMode.ScaleToFit);

            Handles.DrawSolidRectangleWithOutline(addRect, new Color(0, 0, 0, 0), Color.white);

            if (GUI.Button(addRect, "+", _transparentButtonStyle))
                SpriteImport();

            if (GUI.Button(mbRect, "-"))
                DestroyAction?.Invoke(this);

            GUI.EndGroup();
        }

        private void SpriteImport()
        {
            string path = EditorUtility.OpenFilePanel("画像を選択", "", "png,jpg,jpeg");

            if (!string.IsNullOrEmpty(path))
            {
                byte[] data = File.ReadAllBytes(path);

                _stateTex = new Texture2D(2, 2);
                _stateTex.LoadImage(data);
            }
        }
    }
}