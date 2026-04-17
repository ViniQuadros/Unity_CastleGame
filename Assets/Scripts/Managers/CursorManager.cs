// Manages all the textures used for the cursor in the game

using UnityEngine;

public class CursorManager : MonoBehaviour
{
    [SerializeField] private Texture2D defaultCursorTexture;
    [SerializeField] private Texture2D clickCursorTexture;

    private Vector2 cursorHotSpot;

    public void SetDefaultCursor()
    {
        cursorHotSpot = Vector2.zero;
        Cursor.SetCursor(defaultCursorTexture, cursorHotSpot, CursorMode.Auto);
    }

    public void SetGrabCursor()
    {

    }

    public void SetClickCursor()
    {
        cursorHotSpot = new Vector2(16f, 16f);
        Cursor.SetCursor(clickCursorTexture, cursorHotSpot, CursorMode.Auto);
    }
}
