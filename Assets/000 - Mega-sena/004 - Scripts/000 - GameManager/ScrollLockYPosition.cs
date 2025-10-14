using UnityEngine;
using UnityEngine.UI;

public class ScrollLockYPosition : MonoBehaviour
{
    public ScrollRect scrollRect;  // Reference to the ScrollRect
    public float minYPosition = -500f;  // The minimum Y-position to lock (change this value as needed)
    public float maxYPosition = 500f;  // The maximum Y-position to lock (change this value as needed)

    void Update()
    {
        // Get the current Y position of the content inside the scroll rect
        float currentY = scrollRect.content.anchoredPosition.y;

        // Lock the Y position to the maxYPosition if it exceeds the maximum limit
        if (currentY > maxYPosition)
        {
            Vector2 newPosition = new Vector2(scrollRect.content.anchoredPosition.x, maxYPosition);
            scrollRect.content.anchoredPosition = newPosition;
        }
        // Lock the Y position to the minYPosition if it goes below the minimum limit
        else if (currentY < minYPosition)
        {
            Vector2 newPosition = new Vector2(scrollRect.content.anchoredPosition.x, minYPosition);
            scrollRect.content.anchoredPosition = newPosition;
        }
    }
}
