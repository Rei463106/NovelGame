using Cysharp.Threading.Tasks;
using NovelEditer;
using System.Collections.Generic;
using UnityEngine;

/// <summary>話を渡す</summary>
public class StoryGiver : MonoBehaviour
{
    [Header("Story")]
    [SerializeField] private StorySetting _setting;

    private List<IStoryContents> _contentsList = new();

    private void Start()
    {
        Debug.Log(_setting.StoryBox.Title);

        foreach (var s in _setting.StoryBox.PStory.ContentsList)
            _contentsList.Add(s);

        //StoryFinish().Forget();
    }

    private async UniTask StoryFinish()
    {
        Queue<IStoryContents> queue = new();
        foreach (var l in _contentsList)
            queue.Enqueue(l);

        while (queue.Count > 0)
        {
            var q = queue.Dequeue();
            q.Waiter.ContentsExecute();
            await UniTask.WaitUntil(() => q.Waiter.IsClear);
        }
    }
}
