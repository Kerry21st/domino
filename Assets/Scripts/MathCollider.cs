using UnityEngine;

public class MathCollider : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        print(" COLLLLLL" + other.CompareTag("NameCollider "));
        if (other.CompareTag("NameCollider "))
        {
            DragDrop.kolisionON = true;
            Debug.Log("Столкновение с объектом NameCollider.");

            DragDrop dragDrop = other.GetComponentInParent<DragDrop>();
            if (dragDrop != null)
            {
               print("Vizov");
            // dragDrop.OffDragDrop();
            }
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
//        print("off" + other);
        if (other.CompareTag("NameCollider "))
        { 
           // Debug.Log("off Столкновение с объектом NameCollider.");

           // DragDrop dragDrop = other.GetComponentInParent<DragDrop>();
            DragDrop.kolisionON = false;
        }
    }
}