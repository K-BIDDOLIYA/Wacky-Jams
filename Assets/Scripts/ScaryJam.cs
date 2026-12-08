using UnityEngine;

public class ScaryJam : MonoBehaviour
{
    public float popSpeed = 5f;
    public float riseDistance = 1.5f;

    private Vector3 startPosition;
    private Vector3 targetPosition;

    private SpriteRenderer spriteRenderer;

    private bool poppingOut;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        startPosition = transform.localPosition;
        targetPosition = startPosition + Vector3.up * riseDistance;

        spriteRenderer.enabled = false;
    }

    void Update()
    {
        if (poppingOut)
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                targetPosition,
                popSpeed *Time.deltaTime
            );

            if (transform.localPosition == targetPosition)
            {
                poppingOut = false;
            }
        }
    }

    public void Appear()
    {
        spriteRenderer.enabled = true;
    }

    public void PopOut()
    {
        spriteRenderer.enabled = true;
        poppingOut = true;
    }
}

