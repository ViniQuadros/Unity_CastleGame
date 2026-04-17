using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class HorizontalPriceSpacing : MonoBehaviour
{
    public float spacing = 1.5f;
    private int columns = 4;
    private float row = 0f;
    public GameObject priceSprite;
    public Transform pricePosition;

    public void ResetPricePosition(int upgradePrice)
    {
        float spacingX = spacing;
        float spacingY = 0.15f;

        for (int i = 0; i < upgradePrice; i++)
        {
            GameObject priceInstance = Instantiate(priceSprite, pricePosition);
            Transform price = priceInstance.transform;

            int row = i / columns;
            int col = i % columns;

            float x = col * spacingX;
            float y = -row * spacingY;

            price.localPosition = new Vector3(x, y, 0f);
        }

        CenterGrid(upgradePrice, columns);
        columns++;
    }

    void CenterGrid(int count, int columns)
    {
        int rows = Mathf.CeilToInt((float)count / columns);

        for (int r = 0; r < rows; r++)
        {
            int itemsInRow = Mathf.Min(columns, count - r * columns);
            float rowWidth = (itemsInRow - 1) * spacing;
            float offsetX = rowWidth / 2f;

            for (int c = 0; c < itemsInRow; c++)
            {
                int index = r * columns + c;
                Transform item = pricePosition.GetChild(index);

                item.localPosition = new Vector3(
                    item.localPosition.x - offsetX,
                    item.localPosition.y,
                    item.localPosition.z
                );
            }
        }
    }

    public void ClearPrices()
    {
        foreach (Transform child in pricePosition)
        {
            Destroy(child.gameObject);
        }
    }
}


