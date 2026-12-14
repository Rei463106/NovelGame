using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace NovelEditer
{
    public class Dialog : ContentsWaiter
    {
        private List<DialogSetting> _dList = new();

        public Dialog(List<DialogSetting> list) => _dList = list;

        public override void ContentsExecute() => FinishWait().Forget();

        private async UniTask FinishWait()
        {
            Queue<DialogSetting> dQueue = new();
            foreach (DialogSetting dialogSetting in _dList)
                dQueue.Enqueue(dialogSetting);

            while (dQueue.Count > 0)
            {
                var q = dQueue.Dequeue();
                IngameUIManager.IngameInstance.DialogText.text = q.Dialog;
                foreach (var v in q.STFList)
                    v.CallFunction();

                //この間に入力を受けたら進むようにする？
            }

            _isClear = true;
        }
    }
}
