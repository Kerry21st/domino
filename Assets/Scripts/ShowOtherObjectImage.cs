using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ShowOtherObjectImage : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image otherObjectImage;

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Получаем спрайт из объекта, на который наведена мышь
        Sprite sprite = eventData.pointerEnter.GetComponentInChildren<Image>().sprite;

        // Устанавливаем изображение другого объекта в спрайт, на который наведена мышь
        otherObjectImage.sprite = sprite;
        otherObjectImage.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Скрываем изображение другого объекта при выходе мыши
        otherObjectImage.gameObject.SetActive(false);
    }
}