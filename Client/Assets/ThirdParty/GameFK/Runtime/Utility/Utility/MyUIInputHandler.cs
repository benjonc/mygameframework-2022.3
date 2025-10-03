using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MyUtility
{
    public delegate void OnPointerEvent(PointerEventData eventData);
    
    [DisallowMultipleComponent]
    public class MyUIInputHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public event OnPointerEvent OnMouseExit;
        public event OnPointerEvent OnMouseEnter;

        public void OnPointerEnter(PointerEventData eventData)
        {
            OnMouseEnter?.Invoke(eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            OnMouseExit?.Invoke(eventData);
        }

        private void OnDestroy()
        {
            OnMouseExit = null;
            OnMouseEnter = null;
        }
    }
}