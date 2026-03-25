using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DragDrop : MonoBehaviour, IPointerDownHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private bool OndragDrop;
    private float lastClickTime;
    private const float doubleClickTimeThreshold = 0.3f; // Порог для определения двойного клика
    public static bool kolisionON;
    public Text errorCountText;
    public Text errorCountText2;
    public Text errorCountTextinfo;
    private Sprite originalSprite;
    public GameObject ErrorMenu;

    // Список спрайтов
    public List<Sprite> spriteList;

    // Счетчик ошибок
    public int errorCount;

    // Словарь для отслеживания количества взятых разных костей


    // Индекс спрайта, который должен быть заблокирован при старте игры
    public int blockedSpriteIndex = 0;

    private void Start()
    {
        // Блокируем перетаскивание, если текущий спрайт соответствует заблокированному индексу
        if (spriteList.Count > blockedSpriteIndex && GetComponentInChildren<Image>() != null &&
            GetComponentInChildren<Image>().sprite == spriteList[blockedSpriteIndex])
        {
            enabled = false;
        }
    }

    public void OffDragDrop()
    {
        Image image = GetComponentInChildren<Image>();

        Sprite sprite = image.sprite;

        // Проверяем, была ли уже взята эта кость
        if (!DragDropConfig.takenBones.ContainsKey(sprite))
        {
            //  print("111111111111111");
            // Добавляем кость в словарь, если она не была взята
            DragDropConfig.takenBones.Add(sprite, 1);
        }
        else
        {
            //   print("22222222222222222222222222222222");

            // Увеличиваем количество взятых этой кости
            DragDropConfig.takenBones[sprite]++;
            //    print(DragDropConfig.takenBones.Count +"    333333333333333333333333333333333333333333333333");
        }

        // Проверяем, если количество уникальных костей достигло 27, показываем объект ErrorMenu

        print("start события");
        int currentSpriteIndex = spriteList.IndexOf(sprite);
        if (kolisionON)
        {
            print("true события");
            // Получаем спрайт из компонента Image
            if (image == null)
            {
                Debug.LogError("Image component not found in children.");
                return;
            }

            // Получаем индекс текущего спрайта

            // Проверяем условия
            if (currentSpriteIndex != DragDropConfig.lastOffDragDropIndex + 1)
            {
                // Если условия не выполнены, увеличиваем счетчик ошибок
                DragDropConfig.errorCount++;
                Debug.Log("Error count: " + DragDropConfig.errorCount);
                errorCountText.text = "Кол-во ошибок: " + DragDropConfig.errorCount.ToString();
                return;
            }

            // Отключаем перетаскивание
            DragDrop dragDrop = GetComponent<DragDrop>();
            dragDrop.enabled = false;

            // Обновляем индекс последнего спрайта
            DragDropConfig.lastOffDragDropIndex = currentSpriteIndex;
            print("true++ события");
        }

        if (DragDropConfig.takenBones.Count >= 27 & currentSpriteIndex == 27)
        {
            ErrorMenu.SetActive(true);
            // Показываем объект ErrorMenu
            errorCountText2.text = DragDropConfig.errorCount.ToString();
            if (DragDropConfig.errorCount == 0)
            {
            errorCountTextinfo.text = "Молодец! " + errorCountTextinfo.text;
            }     
            if (DragDropConfig.errorCount >= 8)
            {
            errorCountTextinfo.text = "Постарайся лучше! " + errorCountTextinfo.text;
            }
        }
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
        originalSprite = GetComponentInChildren<Image>().sprite;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Проверяем двойной клик
        if (Time.time - lastClickTime < doubleClickTimeThreshold)
        {
            // Поворачиваем объект на 90 градусов
            transform.Rotate(Vector3.forward, 90f);
        }

        lastClickTime = Time.time;

        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        OndragDrop = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
        OndragDrop = false;
        OffDragDrop();
    }
}