using UnityEngine;

/// <summary>
/// Keeps object within screen boundaries.
/// </summary>
public class ScreenBoundary : MonoBehaviour
{
    [Header("Boundary Settings")]
    [SerializeField] private bool useScreenBoundaries = true;
    [SerializeField] private float boundaryPadding = 0.5f; // Відступ від краю екрану
    [SerializeField] private Camera mainCamera; // Опціонально: вказати камеру вручну

    [Header("Boundary Behavior")]
    [SerializeField] private bool clampPosition = true; // Зафіксувати в межах
    [SerializeField] private bool wrapAround = false; // Телепортувати на інший край
    [SerializeField] private bool destroyOnExit = false; // Знищити при виході за межі

    [Header("Visualization")]
    [SerializeField] private bool showBoundaries = true;
    [SerializeField] private Color boundaryColor = Color.green;

    // Private variables
    private float leftBoundary;
    private float rightBoundary;
    private float topBoundary;
    private float bottomBoundary;
    private float objectWidth;
    private float objectHeight;
    private SpriteRenderer spriteRenderer;
    private Collider2D objectCollider;

    // Public properties
    public float LeftBoundary => leftBoundary;
    public float RightBoundary => rightBoundary;
    public float TopBoundary => topBoundary;
    public float BottomBoundary => bottomBoundary;
    public bool IsWithinBoundaries { get; private set; }

    private void Awake()
    {
        // Отримуємо компоненти для визначення розміру об'єкта
        spriteRenderer = GetComponent<SpriteRenderer>();
        objectCollider = GetComponent<Collider2D>();

        // Автоматично знайти головну камеру, якщо не вказана
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        CalculateObjectSize();
    }

    private void Start()
    {
        CalculateBoundaries();
    }

    private void Update()
    {
        if (!useScreenBoundaries || mainCamera == null)
            return;

        // Перевіряємо чи камера рухалась
        if (mainCamera.transform.hasChanged)
        {
            CalculateBoundaries();
            mainCamera.transform.hasChanged = false;
        }

        // Перевіряємо позицію об'єкта
        CheckPosition();
    }

    private void LateUpdate()
    {
        if (clampPosition && useScreenBoundaries && mainCamera != null)
        {
            ClampPosition();
        }
    }

    private void CalculateObjectSize()
    {
        // Визначаємо розмір об'єкта для коректних границь
        if (spriteRenderer != null)
        {
            objectWidth = spriteRenderer.bounds.extents.x;
            objectHeight = spriteRenderer.bounds.extents.y;
        }
        else if (objectCollider != null)
        {
            objectWidth = objectCollider.bounds.extents.x;
            objectHeight = objectCollider.bounds.extents.y;
        }
        else
        {
            // Якщо немає ні спрайту, ні колайдера, використовуємо transform.lossyScale
            objectWidth = transform.lossyScale.x / 2;
            objectHeight = transform.lossyScale.y / 2;
        }

        Debug.Log($"Object size calculated: Width = {objectWidth}, Height = {objectHeight}");
    }

    private void CalculateBoundaries()
    {
        if (mainCamera == null) return;

        // Отримуємо границі екрану в світових координатах
        float screenAspect = (float)Screen.width / (float)Screen.height;
        float cameraHeight = mainCamera.orthographic ? mainCamera.orthographicSize : mainCamera.fieldOfView * screenAspect;
        float cameraWidth = mainCamera.orthographic ? cameraHeight * screenAspect : cameraHeight;

        // Розраховуємо границі з урахуванням відступу та половини розміру об'єкта
        leftBoundary = mainCamera.transform.position.x - cameraWidth + boundaryPadding + objectWidth;
        rightBoundary = mainCamera.transform.position.x + cameraWidth - boundaryPadding - objectWidth;
        bottomBoundary = mainCamera.transform.position.y - cameraHeight + boundaryPadding + objectHeight;
        topBoundary = mainCamera.transform.position.y + cameraHeight - boundaryPadding - objectHeight;

        IsWithinBoundaries = true;
    }

    private void CheckPosition()
    {
        Vector3 position = transform.position;
        bool wasWithin = IsWithinBoundaries;

        // Перевіряємо чи об'єкт в межах екрану
        IsWithinBoundaries = position.x >= leftBoundary &&
                            position.x <= rightBoundary &&
                            position.y >= bottomBoundary &&
                            position.y <= topBoundary;

        // Якщо об'єкт тільки-но вийшов за межі
        if (!IsWithinBoundaries && wasWithin)
        {
            OnExitBoundaries();
        }
        // Якщо об'єкт тільки-но повернувся в межі
        else if (IsWithinBoundaries && !wasWithin)
        {
            OnEnterBoundaries();
        }
    }

    private void ClampPosition()
    {
        Vector3 clampedPosition = transform.position;
        bool wasClamped = false;

        // Обмежуємо по X
        if (clampedPosition.x < leftBoundary)
        {
            clampedPosition.x = leftBoundary;
            wasClamped = true;
        }
        else if (clampedPosition.x > rightBoundary)
        {
            clampedPosition.x = rightBoundary;
            wasClamped = true;
        }

        // Обмежуємо по Y (якщо потрібно)
        if (clampedPosition.y < bottomBoundary)
        {
            clampedPosition.y = bottomBoundary;
            wasClamped = true;
        }
        else if (clampedPosition.y > topBoundary)
        {
            clampedPosition.y = topBoundary;
            wasClamped = true;
        }

        // Застосовуємо нову позицію
        if (wasClamped)
        {
            transform.position = clampedPosition;

            // Зупиняємо фізичне тіло, якщо воно є
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = new Vector2(0, rb.velocity.y);
            }
        }
    }

    private void WrapPosition()
    {
        Vector3 wrappedPosition = transform.position;

        // Гортання по горизонталі
        if (wrappedPosition.x < leftBoundary)
        {
            wrappedPosition.x = rightBoundary;
        }
        else if (wrappedPosition.x > rightBoundary)
        {
            wrappedPosition.x = leftBoundary;
        }

        // Гортання по вертикалі (опціонально)
        if (wrappedPosition.y < bottomBoundary)
        {
            wrappedPosition.y = topBoundary;
        }
        else if (wrappedPosition.y > topBoundary)
        {
            wrappedPosition.y = bottomBoundary;
        }

        transform.position = wrappedPosition;
    }

    private void OnExitBoundaries()
    {
        Debug.Log($"{gameObject.name} exited screen boundaries");

        if (wrapAround)
        {
            WrapPosition();
        }
        else if (destroyOnExit)
        {
            Destroy(gameObject);
        }
    }

    private void OnEnterBoundaries()
    {
        Debug.Log($"{gameObject.name} entered screen boundaries");
    }

    /// <summary>
    /// Оновлює границі вручну (корисно при зміні розміру екрану)
    /// </summary>
    public void UpdateBoundaries()
    {
        CalculateBoundaries();
    }

    /// <summary>
    /// Перевіряє чи позиція в межах екрану
    /// </summary>
    public bool IsPositionWithinBoundaries(Vector3 position)
    {
        return position.x >= leftBoundary &&
               position.x <= rightBoundary &&
               position.y >= bottomBoundary &&
               position.y <= topBoundary;
    }

    /// <summary>
    /// Отримує найближчу точку в межах екрану
    /// </summary>
    public Vector3 GetClampedPosition(Vector3 position)
    {
        return new Vector3(
            Mathf.Clamp(position.x, leftBoundary, rightBoundary),
            Mathf.Clamp(position.y, bottomBoundary, topBoundary),
            position.z
        );
    }

    private void OnDrawGizmos()
    {
        if (!showBoundaries || !useScreenBoundaries || mainCamera == null)
            return;

        // Малюємо границі в редакторі
        Gizmos.color = boundaryColor;

        // Отримуємо поточні границі для візуалізації
        float screenAspect = (float)Screen.width / (float)Screen.height;
        float cameraHeight = mainCamera.orthographic ? mainCamera.orthographicSize : mainCamera.fieldOfView * screenAspect;
        float cameraWidth = mainCamera.orthographic ? cameraHeight * screenAspect : cameraHeight;

        Vector3 cameraPos = mainCamera.transform.position;

        // Малюємо рамку екрану
        Gizmos.DrawWireCube(
            cameraPos,
            new Vector3(cameraWidth * 2 - boundaryPadding * 2, cameraHeight * 2 - boundaryPadding * 2, 0)
        );

        // Якщо об'єкт вибраний, малюємо точні границі з урахуванням його розміру
        if (Application.isPlaying)
        {
            Gizmos.color = IsWithinBoundaries ? Color.green : Color.red;
            Vector3 boundarySize = new Vector3(
                rightBoundary - leftBoundary + objectWidth * 2,
                topBoundary - bottomBoundary + objectHeight * 2,
                0
            );
            Vector3 boundaryCenter = new Vector3(
                (leftBoundary + rightBoundary) / 2,
                (bottomBoundary + topBoundary) / 2,
                0
            );
            Gizmos.DrawWireCube(boundaryCenter, boundarySize);
        }
    }
}