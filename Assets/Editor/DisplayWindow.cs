using UnityEditor;

namespace NovelEditer
{
    /// <summary>新しいウィンドウを開くだけ</summary>
    public class DisplayWindow : EditorWindow
    {
        private IWindow _displayW;

        public void Set(IWindow win) => _displayW = win;

        private void OnGUI() => _displayW?.Display();

        private void OnDestroy() => _displayW?.Destroy();
    }
}

