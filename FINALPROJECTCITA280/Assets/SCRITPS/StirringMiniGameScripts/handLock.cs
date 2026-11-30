
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CircularCursor : MonoBehaviour
{
    [Header("References")]
    public RectTransform virtualCursor;
    public Slider stirringSlider;

    [Header("Cursor Settings")]
    public float maxRadius = 200f;
    public float sensitivity = 15f;

    [Header("Stirring Settings")]
    public float rotationsRequired = 20f;
    public float minimumRadius = 30f;

    private Vector2 cursorPosition;

    private float previousAngle;
    private float totalRotation = 0f;
    private bool isStirring = false;
    public bool gameStarted = false;
    public StirringMiniGameDialgo stirringDialog;

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        cursorPosition = Vector2.zero;

        stirringSlider.minValue = 0f;
        stirringSlider.maxValue = 1f;
        stirringSlider.value = 0f;
    }

    void Update()
    {
        if (!gameStarted) return;

        // Get mouse movement
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        // Move virtual cursor
        Vector2 targetPosition =
            cursorPosition + new Vector2(mouseX, mouseY);

        cursorPosition = Vector2.ClampMagnitude(
            targetPosition, maxRadius
        );

        virtualCursor.anchoredPosition = cursorPosition;

        // Only track movement away from the center
        if (cursorPosition.magnitude < minimumRadius)
        {
            isStirring = false;
            return;
        }

        // Get current cursor angle
        float currentAngle = Mathf.Atan2(
            cursorPosition.y,
            cursorPosition.x
        ) * Mathf.Rad2Deg;

        if (!isStirring)
        {
            previousAngle = currentAngle;
            isStirring = true;
            return;
        }

        // Calculate rotation since last frame
        float angleDifference = Mathf.DeltaAngle(
            previousAngle,
            currentAngle
        );

        // Add rotation continuously
        totalRotation += Mathf.Abs(angleDifference);

        previousAngle = currentAngle;

        // Convert degrees into rotations
        float rotations = totalRotation / 360f;

        // Continuously update slider
        stirringSlider.value = Mathf.Clamp01(
            rotations / rotationsRequired
        );

        if (rotations >= rotationsRequired)
        {
            //Debug.Log("Stirring Complete!");
            enabled = false;
            stirringDialog.PlaySuccess(() =>
            {
                SceneManager.LoadScene("FinishingTheSoup");
            });
            
        }
    }
}
