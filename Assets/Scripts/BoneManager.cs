using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BoneManager : MonoBehaviour
{
    public List<Sprite> boneSprites; // Список спрайтов костей
    public List<GameObject> boneObjects; // Список объектов костей

    void Start()
    {
        ShuffleBoneSprites(); // Перемешиваем спрайты костей
        ApplyBoneSprites(); // Применяем спрайты костей к объектам Image
    }

    // Метод для перемешивания спрайтов костей
    void ShuffleBoneSprites()
    {
        for (int i = 0; i < boneSprites.Count; i++)
        {
            Sprite temp = boneSprites[i];
            int randomIndex = Random.Range(i, boneSprites.Count);
            boneSprites[i] = boneSprites[randomIndex];
            boneSprites[randomIndex] = temp;
        }
    }

    // Метод для применения спрайтов костей к объектам Image
    void ApplyBoneSprites()
    {
        foreach (GameObject boneObject in boneObjects)
        {
            // Находим дочерний объект NameCollider
            Transform nameCollider = boneObject.transform.Find("NameCollider");

            // Проверяем, что NameCollider был найден
            if (nameCollider != null)
            {
                // Получаем компонент Image из NameCollider
                Image image = nameCollider.GetComponent<Image>();

                // Проверяем, есть ли спрайт для данного объекта Image
                if (boneSprites.Count > 0)
                {
                    // Применяем спрайт кости к объекту Image
                    image.sprite = boneSprites[0];
                    boneSprites.RemoveAt(0); // Удаляем использованный спрайт из списка
                }
                else
                {
                    // Если спрайты закончились, отключаем объект Image
                    image.gameObject.SetActive(false);
                }
            }
        }
    }
}