using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;         // How quickly the player moves toward the target
    public float minX = -8f;
    public float maxX = 8f;

    private float playerY;
    private Plane movementPlane;
    private Vector3 lastWorldPos;
    private bool isDragging = false;

    private float targetX; // Smooth target position

    void Start()
    {
        playerY = transform.position.y;
        movementPlane = new Plane(Vector3.up, new Vector3(0, playerY, 0));
        targetX = transform.position.x;
    }

    void Update()
    {
#if UNITY_EDITOR
        HandleMouseInput();
#else
        HandleTouchInput();
#endif

        SmoothMove();
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (GetWorldPosition(Input.mousePosition, out lastWorldPos))
                isDragging = true;
        }
        else if (Input.GetMouseButton(0) && isDragging)
        {
            if (GetWorldPosition(Input.mousePosition, out Vector3 currentWorldPos))
            {
                float deltaX = currentWorldPos.x - lastWorldPos.x;
                targetX += deltaX;
                targetX = Mathf.Clamp(targetX, minX, maxX);
                lastWorldPos = currentWorldPos;
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }

    void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (GetWorldPosition(touch.position, out Vector3 touchWorldPos))
            {
                if (touch.phase == TouchPhase.Began)
                {
                    lastWorldPos = touchWorldPos;
                    isDragging = true;
                }
                else if ((touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary) && isDragging)
                {
                    float deltaX = touchWorldPos.x - lastWorldPos.x;
                    targetX += deltaX;
                    targetX = Mathf.Clamp(targetX, minX, maxX);
                    lastWorldPos = touchWorldPos;
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    isDragging = false;
                }
            }
        }
    }

    void SmoothMove()
    {
        Vector3 currentPos = transform.position;
        currentPos.x = Mathf.Lerp(currentPos.x, targetX, Time.deltaTime * moveSpeed);
        transform.position = currentPos;
    }

    bool GetWorldPosition(Vector3 screenPos, out Vector3 worldPos)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        if (movementPlane.Raycast(ray, out float enter))
        {
            worldPos = ray.GetPoint(enter);
            return true;
        }
        worldPos = Vector3.zero;
        return false;
    }
}
