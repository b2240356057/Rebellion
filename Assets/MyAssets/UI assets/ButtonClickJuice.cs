using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[DisallowMultipleComponent]
public class ButtonClickJuice : MonoBehaviour
{
    [Header("Kıvılcım Ayarları")]
    [SerializeField] private int particleCount = 12;       // Çıkacak kıvılcım sayısı
    [SerializeField] private float burstSpeed = 250f;      // Fırlama hızı
    [SerializeField] private float lifetime = 0.35f;       // Ekranda kalma süresi
    [SerializeField] private float particleSize = 8f;      // Piksel boyutu
    [SerializeField] private Color startColor = new Color(1f, 0.8f, 0.2f); // Parlak sarı
    [SerializeField] private Color endColor = new Color(1f, 0.3f, 0f, 0f); // Turuncu ve şeffaf
    [Header("Dikdörtgen Efekt")]
    [SerializeField] private bool showRing = true;
    [SerializeField] private float ringPadding = 18f;
    [SerializeField] private float ringBorderSize = 3f;
    [SerializeField] private float ringLifetime = 0.25f;

    private Button button;
    private Sprite particleSprite;
    private Sprite rectangleBorderSprite;

    private void Awake()
    {
        button = GetComponent<Button>();
        particleSprite = CreateParticleSprite();
        rectangleBorderSprite = CreateRectangleBorderSprite();
    }

    private void OnEnable()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (button != null)
        {
            button.onClick.AddListener(SpawnBurst);
        }
    }

    private void OnDisable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(SpawnBurst);
        }
    }

    public void SpawnBurst()
    {
        for (int i = 0; i < particleCount; i++)
        {
            StartCoroutine(AnimateSpark());
        }

        if (showRing)
        {
            StartCoroutine(AnimateRing());
        }
    }

    private IEnumerator AnimateSpark()
    {
        GameObject spark = new GameObject("UISpark", typeof(RectTransform), typeof(Image));
        spark.transform.SetParent(transform, false);

        RectTransform rt = spark.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(particleSize, particleSize);

        RectTransform buttonRect = transform as RectTransform;
        Vector2 buttonSize = buttonRect != null ? buttonRect.rect.size : Vector2.zero;
        Vector2 randomEdgePoint = GetRandomButtonEdgePoint(buttonSize);
        rt.anchoredPosition = randomEdgePoint;

        Image img = spark.GetComponent<Image>();
        img.raycastTarget = false;
        img.sprite = particleSprite;
        img.preserveAspect = true;

        Vector2 outwardDirection = randomEdgePoint.normalized;
        if (outwardDirection.sqrMagnitude < 0.01f)
        {
            outwardDirection = Random.insideUnitCircle.normalized;
        }
        float speed = Random.Range(burstSpeed * 0.5f, burstSpeed);

        float elapsed = 0f;
        while (elapsed < lifetime)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / lifetime;

            rt.anchoredPosition += outwardDirection * speed * Time.unscaledDeltaTime;
            rt.localScale = Vector3.one * (1f - t);
            img.color = Color.Lerp(startColor, endColor, t);

            yield return null;
        }

        Destroy(spark);
    }

    private IEnumerator AnimateRing()
    {
        RectTransform buttonRect = transform as RectTransform;
        Vector2 buttonSize = buttonRect != null ? buttonRect.rect.size : new Vector2(ringPadding * 2f, ringPadding * 2f);

        GameObject ring = new GameObject("UIButtonRectanglePulse", typeof(RectTransform), typeof(Image));
        ring.transform.SetParent(transform, false);
        ring.transform.SetAsLastSibling();

        RectTransform rt = ring.GetComponent<RectTransform>();
        rt.localPosition = Vector3.zero;
        rt.sizeDelta = buttonSize;

        Image img = ring.GetComponent<Image>();
        img.raycastTarget = false;
        img.sprite = rectangleBorderSprite;
        img.type = Image.Type.Simple;
        img.color = new Color(startColor.r, startColor.g, startColor.b, 0.8f);

        float elapsed = 0f;
        while (elapsed < ringLifetime)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / ringLifetime);
            Vector2 startSize = buttonSize - new Vector2(ringBorderSize, ringBorderSize);
            Vector2 endSize = buttonSize + new Vector2(ringPadding * 2f, ringPadding * 2f);
            rt.sizeDelta = Vector2.Lerp(startSize, endSize, t);

            Color ringColor = img.color;
            ringColor.a = Mathf.Lerp(0.8f, 0f, t);
            img.color = ringColor;
            yield return null;
        }

        Destroy(ring);
    }

    private Vector2 GetRandomButtonEdgePoint(Vector2 buttonSize)
    {
        float halfWidth = buttonSize.x * 0.5f;
        float halfHeight = buttonSize.y * 0.5f;

        switch (Random.Range(0, 4))
        {
            case 0:
                return new Vector2(Random.Range(-halfWidth, halfWidth), halfHeight);
            case 1:
                return new Vector2(Random.Range(-halfWidth, halfWidth), -halfHeight);
            case 2:
                return new Vector2(-halfWidth, Random.Range(-halfHeight, halfHeight));
            default:
                return new Vector2(halfWidth, Random.Range(-halfHeight, halfHeight));
        }
    }

    private Sprite CreateRectangleBorderSprite()
    {
        const int textureSize = 32;
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        texture.name = "ButtonRectangleBorder";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        const int border = 3;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                bool isBorder = x < border || x >= textureSize - border ||
                                y < border || y >= textureSize - border;
                texture.SetPixel(x, y, isBorder ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, textureSize, textureSize), new Vector2(0.5f, 0.5f), 32f);
    }

    private Sprite CreateParticleSprite()
    {
        const int textureSize = 32;
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        texture.name = "ButtonClickParticle";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        float center = (textureSize - 1) * 0.5f;
        float radius = textureSize * 0.5f;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                float alpha = Mathf.Clamp01((radius - distance) / (radius * 0.45f));
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, textureSize, textureSize), new Vector2(0.5f, 0.5f), 32f);
    }
}