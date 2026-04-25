using UnityEngine;
using UnityEngine.InputSystem;

public class PainterInput : MonoBehaviour
{
    private PaintablePart lockedPart = null;
    private Vector2? lastUV = null;

    private void Update()
    {
        if (Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            HandleHit(true);
        }
        else if (Touchscreen.current.primaryTouch.press.isPressed && lockedPart != null)
        {
            HandleHit(false);
        }

        if (Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
        {
            lockedPart = null;
            lastUV = null;
        }
    }

    private void HandleHit(bool isFirstClick)
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Touchscreen.current.position.ReadValue());

        //RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        RaycastHit2D[] hits = Physics2D.RaycastAll(mousePos, Vector2.zero);

        if (hits.Length == 0)
            return;

        RaycastHit2D closestHit = hits[0];
        int maxOrder = -1;

        foreach (var hit in hits)
        {
            var spriteRenderer = hit.collider.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.sortingOrder>maxOrder)
            {
                maxOrder = spriteRenderer.sortingOrder;
                closestHit = hit;
            }
        }


        if (closestHit.collider == null)
            return;

        PaintablePart hitPart = closestHit.collider.GetComponent<PaintablePart>();
        if (hitPart == null)
            return;

        if (isFirstClick)
            lockedPart = hitPart;

        Vector2 currentUV = CalculateGlobalUV(closestHit, lockedPart.SpriteRenderer);

        if (lastUV.HasValue)
        {
            float dist = Vector2.Distance(lastUV.Value, currentUV);
            int steps = Mathf.CeilToInt(dist / (PaintManager.Instance.BrushSize * 0.2f));

            for (int i = 1; i <= steps; i++)
            {
                Vector2 lerpedUV = Vector2.Lerp(lastUV.Value, currentUV, (float)i / steps);
                PaintManager.Instance.Paint(lerpedUV, lockedPart.SpriteRenderer.sprite.textureRect);
            }
        }
        else
            PaintManager.Instance.Paint(currentUV, lockedPart.SpriteRenderer.sprite.textureRect);

        lastUV = currentUV;
    }

    private Vector2 CalculateGlobalUV(RaycastHit2D hit, SpriteRenderer spriteRenderer)
    {
        Sprite sprite = spriteRenderer.sprite;
        Vector2 localPos = spriteRenderer.transform.InverseTransformPoint(hit.point);

        float posX = Mathf.InverseLerp(sprite.bounds.min.x, sprite.bounds.max.x, localPos.x);
        float posY = Mathf.InverseLerp(sprite.bounds.min.y, sprite.bounds.max.y, localPos.y);

        Rect r = sprite.textureRect;
        float u = (r.x + (posX * r.width)) / sprite.texture.width;
        float v = (r.y + (posY * r.height)) / sprite.texture.height;

        return new Vector2(u, v);
    }
}