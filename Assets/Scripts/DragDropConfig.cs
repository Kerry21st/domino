using UnityEngine;
using System.Collections.Generic;
public static class DragDropConfig
{
    public static int lastOffDragDropIndex = 0;
    public static int errorCount;
   
    // Статическое поле для хранения информации о количестве взятых разных костей
    public static Dictionary<Sprite, int> takenBones = new Dictionary<Sprite, int>();

}