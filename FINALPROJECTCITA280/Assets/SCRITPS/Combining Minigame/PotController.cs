using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PotController : MonoBehaviour
{
    public enum PotState
    {
        Clean,
        Water,
        Broth
    }

    [Header("Required Recipe (Water + All Ingredients Needed)")]
    [SerializeField] private bool requireWaterFirst = true;
    [SerializeField] private bool failIfFoodBeforeWater = true;

    [Tooltip("Exact IDs required to win (including water).")]
    [SerializeField]
    private List<string> requiredIngredients = new List<string>
    {
        "water",
        "onion",
        "tomato",
        "celery",
        "carrot",
        "sausage",
        "limabean",
        "okra"
    };

    [Header("Ingredient Limits")]
    [Tooltip("Max times any single item (including water) can be added; adding a 3rd triggers failure.")]
    [SerializeField] private int maxDropsPerItem = 2;

    [Tooltip("Automatically triggers win dialogue once every required item (including water) is in the pot.")]
    [SerializeField] private bool autoSucceedWhenAllAdded = true;

    [Header("Debugging")]
    [SerializeField] private bool logRecipeProgress = true;

    [Header("Pot Sprites")]
    [SerializeField] private SpriteRenderer potSpriteRenderer;
    [SerializeField] private Sprite cleanPotSprite;
    [SerializeField] private Sprite waterPotSprite;
    [SerializeField] private Sprite brothPotSprite;
    [SerializeField] private bool shiftToBrothOnFirstIngredient = true;

    [Header("Spawn Area")]
    [Tooltip("Radius of the inner bowl in world units (leave <= 0 to auto-detect from CircleCollider2D).")]
    [SerializeField] private float innerRadiusOverride = 0f;
    [SerializeField] private Vector2 spawnOffset = Vector2.zero;
    [SerializeField] private float edgePadding = 0.25f;
    [SerializeField] private Transform spawnedItemsParent;

    private readonly Dictionary<string, int> ingredientCounts = new Dictionary<string, int>();
    private readonly List<GameObject> spawnedCopies = new List<GameObject>();
    private DraggableIngredient[] sceneIngredients;
    private bool hasFailed = false;
    private bool hasCompleted = false;
    public DialogueManager dialgoueForGame;

    public PotState CurrentState { get; private set; } = PotState.Clean;
    public bool HasWater => CurrentState == PotState.Water || CurrentState == PotState.Broth;

    private void Awake()
    {
        autoSucceedWhenAllAdded = true;
        sceneIngredients = FindObjectsByType<DraggableIngredient>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        if (potSpriteRenderer == null)
        {
            potSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (cleanPotSprite == null && potSpriteRenderer != null)
        {
            cleanPotSprite = potSpriteRenderer.sprite;
        }

        ApplyStateVisuals();
    }

    public bool TryAcceptIngredient(DraggableIngredient ingredient)
    {
        if (ingredient == null || hasCompleted || hasFailed) return false;

        bool isWater = ingredient.Kind == DraggableIngredient.IngredientKind.WaterBlue
            || (!string.IsNullOrWhiteSpace(ingredient.IngredientId) && ingredient.IngredientId.Trim().ToLowerInvariant() == "water");

        string id = isWater
            ? "water"
            : NormalizeId(string.IsNullOrWhiteSpace(ingredient.IngredientId)
                ? ingredient.gameObject.name
                : ingredient.IngredientId);

        // 1. Water must go in first if required
        if (requireWaterFirst && !HasWater && !isWater)
        {
            if (failIfFoodBeforeWater)
            {
                TriggerFailure();
            }
            return false;
        }

        // 2. Max 2 of any item; adding a 3rd triggers failure
        ingredientCounts.TryGetValue(id, out int currentCount);
        if (currentCount + 1 > maxDropsPerItem)
        {
            TriggerFailure();
            return false;
        }

        // 3. Apply water or spawn cut-up ingredient pieces
        if (isWater)
        {
            AddWater();
        }
        else
        {
            SpawnMultipliedItems(ingredient.SpawnSource, ingredient.MultiplyCount);
        }

        ingredientCounts[id] = currentCount + 1;

        if (logRecipeProgress)
        {
            Debug.Log($"[PotController] Added '{id}' (count: {ingredientCounts[id]}). Missing for win: {GetMissingSummary()}");
        }

        // 4. Check win condition once all required items + water are in the pot
        if (autoSucceedWhenAllAdded && HasAllRequiredIngredients())
        {
            TriggerSuccess();
        }

        return true;
    }

    public void CheckRecipeAndFinish()
    {
        if (hasCompleted || hasFailed) return;

        if (HasAllRequiredIngredients())
        {
            TriggerSuccess();
        }
        else
        {
            TriggerFailure();
        }
    }

    private bool HasAllRequiredIngredients()
    {
        if (!HasWater) return false;

        foreach (string req in requiredIngredients)
        {
            string normalized = NormalizeId(req);
            if (string.IsNullOrEmpty(normalized)) continue;

            if (!ingredientCounts.TryGetValue(normalized, out int count) || count < 1)
            {
                return false;
            }
        }

        return true;
    }

    private string GetMissingSummary()
    {
        List<string> missing = new List<string>();
        if (!HasWater) missing.Add("water");

        foreach (string req in requiredIngredients)
        {
            string normalized = NormalizeId(req);
            if (string.IsNullOrEmpty(normalized)) continue;

            if (!ingredientCounts.TryGetValue(normalized, out int count) || count < 1)
            {
                if (!missing.Contains(normalized))
                {
                    missing.Add(normalized);
                }
            }
        }

        return missing.Count == 0 ? "NONE (WIN!)" : string.Join(", ", missing);
    }

    private static string NormalizeId(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        return raw.Trim().ToLowerInvariant().Replace(" ", "").Replace("_", "");
    }

    private void TriggerSuccess()
    {
        if (hasCompleted) return;
        hasCompleted = true;

        DialogueManager dialogue = FindFirstObjectByType<DialogueManager>();
        if (dialogue != null)
        {

            dialgoueForGame.PlaySuccess(() =>
            {
                SceneManager.LoadScene("StirringMinigame");
            });
            
            //dialogue.PlaySuccess();
        }
        else
        {
            Debug.LogWarning("[PotController] Win condition reached, but no DialogueManager was found in the scene.");
        }
    }

    private void TriggerFailure()
    {
        if (hasFailed) return;
        hasFailed = true;

        DialogueManager dialogue = FindFirstObjectByType<DialogueManager>();
        if (dialogue != null)
        {
            dialogue.PlayFailure(ResetPot);
        }
        else
        {
            ResetPot();
        }
    }

    public void AddWater()
    {
        if (CurrentState == PotState.Clean)
        {
            CurrentState = PotState.Water;
            ApplyStateVisuals();
        }
    }

    public void SpawnMultipliedItems(GameObject itemPrefab, int count)
    {
        if (itemPrefab == null || count <= 0) return;

        if (shiftToBrothOnFirstIngredient && HasWater && CurrentState != PotState.Broth)
        {
            CurrentState = PotState.Broth;
            ApplyStateVisuals();
        }

        float radius = GetEffectiveRadius();
        Vector3 center = transform.position + new Vector3(spawnOffset.x, spawnOffset.y, 0f);

        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float dist = Mathf.Sqrt(Random.Range(0f, 1f)) * radius;

            Vector3 spawnPos = new Vector3(
                center.x + Mathf.Cos(angle) * dist,
                center.y + Mathf.Sin(angle) * dist,
                center.z - 0.01f
            );

            GameObject copy = Instantiate(itemPrefab, spawnPos, Quaternion.identity, spawnedItemsParent);
            spawnedCopies.Add(copy);

            if (copy.TryGetComponent<DraggableIngredient>(out var drag))
            {
                Destroy(drag);
            }

            foreach (var col in copy.GetComponentsInChildren<Collider2D>())
            {
                col.enabled = false;
            }

            if (potSpriteRenderer != null)
            {
                foreach (var sr in copy.GetComponentsInChildren<SpriteRenderer>())
                {
                    sr.sortingLayerID = potSpriteRenderer.sortingLayerID;
                    sr.sortingOrder = potSpriteRenderer.sortingOrder + 2;
                }
            }
        }
    }

    public void ResetPot()
    {
        ingredientCounts.Clear();
        hasFailed = false;
        hasCompleted = false;
        CurrentState = PotState.Clean;
        ApplyStateVisuals();

        for (int i = spawnedCopies.Count - 1; i >= 0; i--)
        {
            if (spawnedCopies[i] != null)
            {
                Destroy(spawnedCopies[i]);
            }
        }
        spawnedCopies.Clear();

        if (spawnedItemsParent != null)
        {
            for (int i = spawnedItemsParent.childCount - 1; i >= 0; i--)
            {
                Destroy(spawnedItemsParent.GetChild(i).gameObject);
            }
        }

        if (sceneIngredients != null)
        {
            foreach (var item in sceneIngredients)
            {
                if (item != null)
                {
                    item.ResetIngredient();
                }
            }
        }
    }

    private void ApplyStateVisuals()
    {
        if (potSpriteRenderer == null) return;

        potSpriteRenderer.color = Color.white;

        switch (CurrentState)
        {
            case PotState.Clean:
                if (cleanPotSprite != null) potSpriteRenderer.sprite = cleanPotSprite;
                break;
            case PotState.Water:
                if (waterPotSprite != null) potSpriteRenderer.sprite = waterPotSprite;
                break;
            case PotState.Broth:
                if (brothPotSprite != null) potSpriteRenderer.sprite = brothPotSprite;
                else if (waterPotSprite != null) potSpriteRenderer.sprite = waterPotSprite;
                break;
        }
    }

    private float GetEffectiveRadius()
    {
        if (innerRadiusOverride > 0f)
        {
            return Mathf.Max(0.05f, innerRadiusOverride - edgePadding);
        }

        if (TryGetComponent<CircleCollider2D>(out var col))
        {
            float scale = Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
            return Mathf.Max(0.05f, col.radius * scale - edgePadding);
        }

        return 1.0f;
    }
}