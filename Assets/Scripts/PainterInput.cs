using UnityEngine;

public class PainterInput : MonoBehaviour
{
    private PaintablePart lockedPart = null;
    private Vector2? lastUV = null;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandleHit(true);
        }
        else if (Input.GetMouseButton(0) && lockedPart != null)
        {
            HandleHit(false);
        }

        if (Input.GetMouseButtonUp(0))
        {
            lockedPart = null;
            lastUV = null;
        }
    }

    private void HandleHit(bool isFirstClick)
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider == null)
            return;

        PaintablePart hitPart = hit.collider.GetComponent<PaintablePart>();
        if (hitPart == null)
            return;

        if (isFirstClick)
            lockedPart = hitPart;

        Vector2 currentUV = CalculateGlobalUV(hit, lockedPart.SpriteRenderer);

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