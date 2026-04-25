using UnityEngine;

public class PaintablePart : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propBlock;

    public SpriteRenderer SpriteRenderer => spriteRenderer;


    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        propBlock = new MaterialPropertyBlock();
        UpdateTexture();
    }

    public void UpdateTexture()
    {
        
        spriteRenderer.GetPropertyBlock(propBlock);        
        propBlock.SetTexture("_MainTex", PaintManager.Instance.RenderTexture);
        spriteRenderer.SetPropertyBlock(propBlock);
        
    }

}
