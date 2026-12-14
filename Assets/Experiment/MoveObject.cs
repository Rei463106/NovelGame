using UnityEngine;
using UnityEngine.EventSystems;

public class MoveObject : MonoBehaviour,IDragHandler
{
    //private void Update()
    //{
    //    DragAction();
    //}

    //public void DragAction()
    //{
    //    Debug.Log("よ！");
      
    //}

    //GameObjectにはこれを使う、UIとかはインターフェースを使う？
    public void MouseDrag()
    {
        Vector3 pos = Input.mousePosition;
        pos.z = 5f; //これが無いと画面に映らない(スクリーン座標からワールド座標に直した時、pos.z=0だと、カメラのある位置と同じになるから？)
        Vector3 mouseWorldpos = Camera.main.ScreenToWorldPoint(pos);

        transform.position = mouseWorldpos;
    }

    public void OnDrag(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }
}
