using UnityEngine;

[RequireComponent(typeof(A2Health))]
public class A2HealthBar : MonoBehaviour
{
    [Header("Bar")]
    [SerializeField] Vector2 size = new Vector2(1f, 0.12f); // Width and height in world units
    [SerializeField] float heightOffset = 1f; // How far above player's pivot the bar sits
    [SerializeField] int sortingOrder = 100; // Keeps bar drawn in front of sprites

    [Header("Colors")]
    [SerializeField] Color backColor = new Color(0f, 0f, 0f, 0.6f);
    [SerializeField] Color fullColor = Color.green; 
    [SerializeField] Color lowColor = Color.red; 

    A2Health health;
    Transform root;
    Transform fill;
    SpriteRenderer fillSr;

    void Awake()
    {
        health = GetComponent<A2Health>();

        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f); // Pivot on the left edge so the bar shrinks toward the left

        root = new GameObject("PlayerHealthBar").transform; // Not parented to the player, so it ignores flips and scale
        CreatePart("Back", sprite, backColor, sortingOrder, size.x);
        fill = CreatePart("Fill", sprite, fullColor, sortingOrder + 1, size.x);
        fillSr = fill.GetComponent<SpriteRenderer>();
    }

    Transform CreatePart(string partName, Sprite sprite, Color color, int order, float width)
    {
        GameObject go = new GameObject(partName);
        go.transform.SetParent(root, false);
        go.transform.localPosition = new Vector3(-size.x / 2f, 0f, 0f); // Centers the bar over the player
        go.transform.localScale = new Vector3(width, size.y, 1f);

        SpriteRenderer sprite2D = go.AddComponent<SpriteRenderer>();
        sprite2D.sprite = sprite;
        sprite2D.color = color;
        sprite2D.sortingOrder = order;
        return go.transform;
    }

    void OnEnable() => health.OnHealthChanged += Refresh; // Starts listening for health changes
    void OnDisable() => health.OnHealthChanged -= Refresh; // Stops listening
    void Start() => Refresh(health.Current, health.Max); 

    void LateUpdate()
    {
        root.position = transform.position + Vector3.up * heightOffset; // Follows the player after movement is done
    }

    void Refresh(int current, int max)
    {
        float t = (float)current / max; // 0 to 1
        fill.localScale = new Vector3(size.x * t, size.y, 1f);
        fillSr.color = Color.Lerp(lowColor, fullColor, t);
    }

    void OnDestroy()
    {
        if (root != null) Destroy(root.gameObject); // Cleans up the bar with the player
    }
}