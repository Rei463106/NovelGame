using System;
using UnityEngine;

namespace NovelEditer
{
    public interface IDisplayStoryUI
    {
        public float MyHeight { get; }
        public void DisplayInside(Rect rect);
    }

    /// <summary>追加する役目</summary>
    public interface IStorySkill
    {
        public event Action<IStoryContents> HandlerAddAction;
        public void PushExecute();
    }

    /// <summary>一番大きいリストの要素の中身</summary>
    public interface IStoryContents : IDisplayStoryUI
    {
        public ContentsWaiter Waiter { get; }
    }

    /// <summary>一番大きいリストの要素の中のリスト内のAction描写</summary>
    public interface IStoryAction : IDisplayStoryUI { public void CallFunction(); }
}
