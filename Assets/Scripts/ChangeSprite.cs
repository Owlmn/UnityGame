using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class HoverButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image image;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hoverSprite;

    void Start()
    {
        image = GetComponent<Image>();
        if (normalSprite != null)
        {
            image.sprite = normalSprite; // Установка спрайта по умолчанию
        }
    }

    // Вызывается при наведении курсора
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverSprite != null)
        {
            image.sprite = hoverSprite;
        }
    }

    // Вызывается при отведении курсора
    public void OnPointerExit(PointerEventData eventData)
    {
        if (normalSprite != null)
        {
            image.sprite = normalSprite;
        }
    }
}
