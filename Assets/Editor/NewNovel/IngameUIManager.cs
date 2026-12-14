using UnityEngine;

namespace NovelEditer
{
    public class IngameUIManager : MonoBehaviour
    {
        [Header("IngameのUI設定")]
        [SerializeField] private static IngameUIHub _instance;

        public static IngameUIHub IngameInstance => _instance;
    }
}

