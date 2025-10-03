using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonScale : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        _oldScale = transform.localScale;
        transform.localScale = _scaleValue * _oldScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.localScale = _oldScale;
    }

    [SerializeField]
    private float _scaleValue;
    
    private Vector3 _oldScale;
}
