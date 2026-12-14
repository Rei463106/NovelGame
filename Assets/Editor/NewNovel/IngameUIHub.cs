using System;
using UnityEngine;
using UnityEngine.UI;

namespace NovelEditer
{
    [Serializable]
    public class IngameUIHub
    {
        [Header("セリフ")]
        [SerializeField] private Text _dialogText;

        public Text DialogText => _dialogText;
    }
}
