using UnityEngine;

namespace NovelEditer
{
    [CreateAssetMenu(fileName = "StorySetting", menuName = "Scriptable Objects/StorySetting")]
    public class StorySetting : ScriptableObject
    {
        public int _selectIndex;

        public StoryBox StoryBox { get { return StoryWindow.SList.ToArray().Length > 0 ? StoryWindow.SList[_selectIndex] : null; } }
    }
}

