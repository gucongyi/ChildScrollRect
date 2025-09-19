// 子ScrollRect控制脚本
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChildScrollRect : ScrollRect
{
    ScrollRect parentScrollRect;
    bool isParentDrag = false;

    protected override void Awake()
    {
        //用parent来获取，不然获取到了自己
        parentScrollRect = transform.parent.GetComponentInParent<ScrollRect>();
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        // 根据方向选择处理对象
        if (Mathf.Abs(eventData.delta.x) > Mathf.Abs(eventData.delta.y))
        {
            base.OnBeginDrag(eventData);
            isParentDrag = false;
        }
        else
        {
            parentScrollRect.OnBeginDrag(eventData);
            isParentDrag = true;
        }
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if (isParentDrag)
        {
            parentScrollRect.OnDrag(eventData);
        }
        else 
        {
            base.OnDrag(eventData);
        }
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        if (isParentDrag)
        {
            parentScrollRect.OnEndDrag(eventData);
        }
        else
        {
            base.OnEndDrag(eventData);
        }
    }
}
