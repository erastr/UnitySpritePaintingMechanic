using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class PaintManager : MonoBehaviour
{

    [SerializeField] private Shader painterShader;
    [SerializeField] private Texture2D originalTexture;


    [Header("Brush Settings")]
    public Color brushColor = Color.red;
    [SerializeField][Range(0.001f, 0.2f)] private float brushSize = 0.05f;
    [SerializeField][Range(0f, 1f)] private float hardness = 0.8f;

    [Header("Forbidden Color Settings")]
    [SerializeField] private Color forbiddenColor = Color.black;
    [SerializeField][Range(0f, 1f)] private float tolerance = 0.1f;

    private RenderTexture renderTexture;
    private Material paintMat;

    public static PaintManager Instance;

    public float BrushSize => brushSize;
    public RenderTexture RenderTexture => renderTexture;
    public Texture2D OriginalTexture => originalTexture;

    [SerializeField] private Button saveButton;


    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(this);

        Application.targetFrameRate = 60;
        saveButton.onClick.AddListener(Save);
        Initialize();
    }

    private async void Initialize()
    {
        // Create RenderTexture
        //renderTexture = new RenderTexture(originalTexture.width, originalTexture.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        renderTexture = new RenderTexture(originalTexture.width, originalTexture.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        renderTexture.useMipMap = false;
        renderTexture.autoGenerateMips = false;
        renderTexture.filterMode = FilterMode.Bilinear;
        renderTexture.name = "TeddyBear";
        renderTexture.Create();

        Texture2D loadedTexture = await LoadTexture("TeddyBear");
        if (loadedTexture != null)
            originalTexture = loadedTexture;

        // Copy originalTexture to renderTexture
        Graphics.Blit(originalTexture, renderTexture);
        // CreateMaterial
        paintMat = new Material(painterShader);

    }

    public void Paint(Vector2 globalUV, Rect textureRect)
    {
        float tw = originalTexture.width;
        float th = originalTexture.height;

        Vector4 bounds = new Vector4(
            textureRect.x / tw,
            textureRect.y / th,
            (textureRect.x + textureRect.width) / tw,
            (textureRect.y + textureRect.height) / th
        );

        paintMat.SetVector("_Bounds", bounds);
        paintMat.SetVector("_Mouse", new Vector4(globalUV.x, globalUV.y, 0, 0));
        paintMat.SetColor("_Color", brushColor);
        paintMat.SetFloat("_BrushSize", brushSize);
        paintMat.SetFloat("_Hardness", hardness);
        paintMat.SetColor("_ForbiddenColor", forbiddenColor);
        paintMat.SetFloat("_Tolerance", tolerance);

        // YENÝ: Maske için orijinal dokuyu gönderiyoruz
        paintMat.SetTexture("_OriginalTex", originalTexture);

        RenderTexture temp = RenderTexture.GetTemporary(renderTexture.width, renderTexture.height, 0, renderTexture.format);

        // ÖNEMLÝ: Android'de transparanlýk bozulmasýn diye Blit öncesi temp'i temizleyebiliriz
        Graphics.Blit(renderTexture, temp, paintMat);
        Graphics.Blit(temp, renderTexture);

        RenderTexture.ReleaseTemporary(temp);
    }

    /*
    public void Paint(Vector2 globalUV, Rect textureRect)
    {
        Debug.Log("Paint");
        float tw = originalTexture.width;
        float th = originalTexture.height;

        // Calculate limits
        Vector4 bounds = new Vector4(
            textureRect.x / tw,
            textureRect.y / th,
            (textureRect.x + textureRect.width) / tw,
            (textureRect.y + textureRect.height) / th
        );

        // Set Shader Values
        paintMat.SetVector("_Bounds", bounds);
        paintMat.SetVector("_Mouse", new Vector4(globalUV.x, globalUV.y, 0, 0));
        paintMat.SetColor("_Color", brushColor);
        paintMat.SetFloat("_BrushSize", brushSize);
        paintMat.SetFloat("_Hardness", hardness);
        paintMat.SetColor("_ForbiddenColor", forbiddenColor);
        paintMat.SetFloat("_Tolerance", tolerance);
        

        // Draw
        RenderTexture temp = RenderTexture.GetTemporary(renderTexture.width, renderTexture.height, 0, renderTexture.format);
        Graphics.Blit(renderTexture, temp, paintMat);
        Graphics.Blit(temp, renderTexture);
        RenderTexture.ReleaseTemporary(temp);

    }
    */

    public void SaveRenderTexture(RenderTexture rt, string fileName)
    {
        AsyncGPUReadback.Request(rt, 0, request =>
        {
            if (request.hasError)
            {
                Debug.LogError("GPU Read failed");
                return;
            }

            var tex = new Texture2D(rt.width, rt.height, rt.graphicsFormat, TextureCreationFlags.None);
            tex.SetPixelData(request.GetData<byte>(), 0);
            tex.Apply();

            byte[] bytes = tex.EncodeToPNG();
            string path = Path.Combine(Application.persistentDataPath, fileName + ".png");
            File.WriteAllBytes(path, bytes);
            Destroy(tex);
        });

    }

    public async Task<Texture2D> LoadTexture(string fileName)
    {
        string path = Path.Combine(Application.persistentDataPath, fileName + ".png");

        if (!File.Exists(path))
        {
            Debug.Log($"{fileName} is not exists returning null");
            return null;
        }

        byte[] bytes = await File.ReadAllBytesAsync(path);
        Texture2D tempTexture = new Texture2D(2, 2);

        if (tempTexture.LoadImage(bytes))
            return tempTexture;
        else
            return null;

    }

    private void Update()
    {
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            SaveRenderTexture(renderTexture, "TeddyBear");
        }
    }

    public void Save()
    {
        SaveRenderTexture(renderTexture, "TeddyBear");
    }
}