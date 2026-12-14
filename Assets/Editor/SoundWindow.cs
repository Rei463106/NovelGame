using UnityEditor;

namespace NovelEditer
{
    public class SoundWindow : EditorWindow
    {


        [MenuItem("Novel/SetSound")]
        private static void Open() => GetWindow<SoundWindow>("SoundWindow");

        private void OnGUI()
        {

        }
    }

}
