using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class Hammer : MonoBehaviour
{
    public Animator animator;
    public Jam[] moles;
    public Camera gameCamera;

    private SpriteRenderer spriteRenderer;
    private Jam clickedJam;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (gameCamera == null)
            gameCamera = Camera.main;

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        foreach (Jam jam in moles)
        {
            if (jam != null)
                jam.OnMoleHit += PlayAnimation;
        }

        Cursor.visible = true;
    }

    void Update()
    {
        // MOBILE TOUCH
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.wasPressedThisFrame)
            {
                int touchID = touch.touchId.ReadValue();

                if (EventSystem.current != null &&
                    EventSystem.current.IsPointerOverGameObject(touchID))
                    return;

                HandleTap(touch.position.ReadValue());
                return;
            }
        }

        // DESKTOP MOUSE
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            HandleTap(Mouse.current.position.ReadValue());
        }
    }

    void HandleTap(Vector2 screenPosition)
    {
        if (gameCamera == null)
            return;

        float distance = Mathf.Abs(
            gameCamera.transform.position.z - transform.position.z
        );

        Vector3 worldPosition = gameCamera.ScreenToWorldPoint(
            new Vector3(screenPosition.x, screenPosition.y, distance)
        );

        Collider2D hit = Physics2D.OverlapPoint(
            new Vector2(worldPosition.x, worldPosition.y)
        );

        if (hit == null)
            return;

        Jam jam = hit.GetComponentInParent<Jam>();

        if (jam == null)
            return;

        clickedJam = jam;

        if (jam.TryHit())
        {
            transform.position = new Vector3(
                jam.transform.position.x,
                jam.transform.position.y,
                transform.position.z
            );
        }
    }

    void PlayAnimation()
    {
        if (clickedJam == null)
            return;

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        if (animator != null)
        {
            animator.ResetTrigger("click");
            animator.SetTrigger("click");
        }
    }

    void OnDestroy()
    {
        foreach (Jam jam in moles)
        {
            if (jam != null)
                jam.OnMoleHit -= PlayAnimation;
        }
    }
}

