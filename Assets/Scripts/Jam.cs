using UnityEngine;

public class Jam : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float lowestY = -0.6f;
    public float highestY = 0.4f;

    [Header("Visibility")]
    public float visibleY = -0.2f;

    private bool moving = false;
    private bool goingUp = false;
    private bool canBeHit = false;

    private SpriteRenderer spriteRenderer;

    public bool IsDown { get; private set; }

    public bool IsReady { get; private set; }

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        SetDown();
    }

    void Update()
    {
        if (moving)
        {
            float targetY = goingUp ? highestY : lowestY;

            Vector3 position = transform.localPosition;

            position.y = Mathf.MoveTowards(
                position.y,
                targetY,
                moveSpeed * Time.deltaTime
            );

            transform.localPosition = position;

            if (Mathf.Abs(position.y - targetY) < 0.01f)
            {
                moving = false;

                if (goingUp)
                {
                    IsReady = true;
                    canBeHit = true;
                }
                else
                {
                    IsDown = true;
                    IsReady = false;
                }
            }
        }

        UpdateVisibility();
    }

    public void SetDown()
    {
        moving = false;
        goingUp = false;
        canBeHit = false;

        Vector3 position = transform.localPosition;
        position.y = lowestY;
        transform.localPosition = position;

        IsDown = true;
        IsReady = false;

        UpdateVisibility();
    }

    public void PopUp()
    {
        if (!IsDown || moving)
            return;

        IsDown = false;
        IsReady = false;
        canBeHit = false;

        goingUp = true;
        moving = true;
    }

    public void PopDown()
    {
        if (IsDown || (!moving && !IsReady))
            return;

        canBeHit = false;
        IsReady = false;

        goingUp = false;
        moving = true;
    }

    void OnMouseDown()
    {
        if (!canBeHit)
            return;

        PopDown();
    }

    void UpdateVisibility()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled =
                transform.localPosition.y > visibleY;
        }
    }
}

