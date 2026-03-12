using UnityEngine;

/// <summary>
/// Marks objects that can be caught and adds score when caught.
/// </summary>
public class CatchableObject : MonoBehaviour
{
    [Header("Object Settings")]
    [SerializeField] private ObjectType objectType = ObjectType.Orange;
    [SerializeField] private bool destroyOnCatch = true;
    [SerializeField] private float destroyDelay = 0.1f;

    [Header("Effects")]
    [SerializeField] private GameObject catchEffect; // Ефект при спійманні
    [SerializeField] private AudioClip catchSound;   // Звук при спійманні
    [SerializeField] private float soundVolume = 1f;

    [Header("Movement (Optional)")]
    [SerializeField] private bool moveDownward = true;
    [SerializeField] private float fallSpeed = 2f;
    [SerializeField] private float rotationSpeed = 30f;

    // Private variables
    private ScoreManager scoreManager;
    private AudioSource audioSource;
    private bool isCaught = false;

    public enum ObjectType
    {
        Orange, // Додає очки
        Blue    // Віднімає очки
    }

    private void Start()
    {
        // Знаходимо ScoreManager на сцені
        scoreManager = FindObjectOfType<ScoreManager>();

        if (scoreManager == null)
        {
            Debug.LogError("ScoreManager not found in scene!");
        }

        // Додаємо AudioSource якщо потрібно
        if (catchSound != null && GetComponent<AudioSource>() == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f; // 3D звук
        }
        else
        {
            audioSource = GetComponent<AudioSource>();
        }

        // Автоматично встановлюємо тег в залежності від типу
        SetTagBasedOnType();
    }

    private void Update()
    {
        // Опціональне падіння вниз
        if (moveDownward)
        {
            transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);
        }

        // Опціональне обертання
        if (rotationSpeed != 0)
        {
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        }
    }

    private void SetTagBasedOnType()
    {
        switch (objectType)
        {
            case ObjectType.Orange:
                gameObject.tag = "Orange";
                break;
            case ObjectType.Blue:
                gameObject.tag = "Blue";
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Перевіряємо чи це гравець і чи об'єкт ще не спійманий
        if (isCaught) return;

        if (other.CompareTag("Player") || other.GetComponent<HorizontalMover>() != null)
        {
            Catch();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Перевіряємо чи це гравець і чи об'єкт ще не спійманий
        if (isCaught) return;

        if (collision.gameObject.CompareTag("Player") ||
            collision.gameObject.GetComponent<HorizontalMover>() != null)
        {
            Catch();
        }
    }

    /// <summary>
    /// Об'єкт спіймано
    /// </summary>
    private void Catch()
    {
        isCaught = true;

        // Додаємо очки
        if (scoreManager != null)
        {
            scoreManager.AddScore(gameObject.tag, transform.position);
        }

        // Відтворюємо звук
        if (catchSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(catchSound, soundVolume);
        }

        // Створюємо ефект
        if (catchEffect != null)
        {
            Instantiate(catchEffect, transform.position, Quaternion.identity);
        }

        // Знищуємо об'єкт
        if (destroyOnCatch)
        {
            // Якщо є звук, чекаємо поки він програється
            if (catchSound != null)
            {
                Destroy(gameObject, catchSound.length);
            }
            else
            {
                Destroy(gameObject, destroyDelay);
            }
        }
    }

    private void OnBecameInvisible()
    {
        // Якщо об'єкт вийшов за межі екрану і не був спійманий
        if (!isCaught && moveDownward)
        {
            Debug.Log($"{gameObject.name} was missed!");
            Destroy(gameObject, 2f); // Знищуємо через 2 секунди
        }
    }
}