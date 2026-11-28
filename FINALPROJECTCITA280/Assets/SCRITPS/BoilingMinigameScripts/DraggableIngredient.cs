using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DraggableIngredient : MonoBehaviour
{
    public enum IngredientKind
    {
        Standard,
        WaterBlue
    }

    [Header("Ingredient Setup")]
    [SerializeField] private string ingredientId = "onion";
    [SerializeField] private IngredientKind ingredientKind = IngredientKind.Standard;
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private int multiplyCount = 3;
    [SerializeField] private bool hideAfterUse = true;
    [SerializeField] private bool returnToStartAfterDrop = true;

    [Header("Drag Feel")]
    [SerializeField] private int dragSortingOrderBoost = 20;

    public string IngredientId => ingredientId;
    public IngredientKind Kind => ingredientKind;
    public GameObject SpawnSource => prefabToSpawn != null ? prefabToSpawn : gameObject;
    public int MultiplyCount => multiplyCount;

    private Camera mainCam;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 startScale;
    private bool startActive;
    private Vector3 dragOffset;
    private bool isDragging;
    private Collider2D[] colliders;
    private SpriteRenderer[] renderers;
    private int[] originalSortingOrders;

    private void Awake()
    {
        mainCam = Camera.main;
        startPosition = transform.position;
        startRotation = transform.rotation;
        startScale = transform.localScale;
        startActive = gameObject.activeSelf;

        colliders = GetComponentsInChildren<Collider2D>();
        renderers = GetComponentsInChildren<SpriteRenderer>();
        originalSortingOrders = new int[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            originalSortingOrders[i] = renderers[i].sortingOrder;
        }
    }

    public void ResetIngredient()
    {
        isDragging = false;
        transform.position = startPosition;
        transform.rotation = startRotation;
        transform.localScale = startScale;

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].sortingOrder = originalSortingOrders[i];
        }

        foreach (var col in colliders)
        {
            if (col != null) col.enabled = true;
        }

        gameObject.SetActive(startActive);
    }

    private void OnMouseDown()
    {
        DialogueManager dialogue = FindFirstObjectByType<DialogueManager>();
        if (dialogue != null && dialogue.IsDialogueOpen) return;

        if (mainCam == null) mainCam = Camera.main;
        isDragging = true;

        Vector3 mouseWorld = GetMouseWorldPosition();
        dragOffset = transform.position - mouseWorld;

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].sortingOrder = originalSortingOrders[i] + dragSortingOrderBoost;
        }
    }

    private void OnMouseDrag()
    {
        if (!isDragging) return;
        transform.position = GetMouseWorldPosition() + dragOffset;
    }

    private void OnMouseUp()
    {
        if (!isDragging) return;
        isDragging = false;

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].sortingOrder = originalSortingOrders[i];
        }

        PotController pot = FindPotUnderCursorOrItem();
        if (pot != null)
        {
            bool accepted = pot.TryAcceptIngredient(this);
            if (accepted)
            {
                if (hideAfterUse)
                {
                    foreach (var col in colliders)
                    {
                        if (col != null) col.enabled = false;
                    }
                    gameObject.SetActive(false);
                }
                else if (returnToStartAfterDrop)
                {
                    transform.position = startPosition;
                }
                return;
            }
        }

        if (returnToStartAfterDrop)
        {
            transform.position = startPosition;
        }
    }

    private PotController FindPotUnderCursorOrItem()
    {
        Vector2 checkPos = mainCam != null ? (Vector2)GetMouseWorldPosition() : (Vector2)transform.position;
        Collider2D[] hits = Physics2D.OverlapPointAll(checkPos);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<PotController>(out var pot))
            {
                return pot;
            }
        }

        Collider2D itemHit = Physics2D.OverlapPoint(transform.position);
        if (itemHit != null && itemHit.TryGetComponent<PotController>(out var itemPot))
        {
            return itemPot;
        }

        return null;
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 screenPos = Input.mousePosition;
        screenPos.z = Mathf.Abs(mainCam.transform.position.z - transform.position.z);
        Vector3 world = mainCam.ScreenToWorldPoint(screenPos);
        world.z = transform.position.z;
        return world;
    }
}