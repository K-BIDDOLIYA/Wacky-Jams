using UnityEngine;
using System;

public class Jam : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float riseDistance = 1f;

    private Vector3 startingPosition;
    private Vector3 raisedPosition;

    private bool moving;
    private bool goingUp;
    private bool canBeHit;

    public bool IsDown { get; private set; }
    public bool IsReady { get; private set; }

    public Action OnMoleHit;

    void Awake()
    {
        startingPosition = transform.localPosition;
        raisedPosition = startingPosition + Vector3.up * riseDistance;
    }

    void Start()
    {
        SetDown();
    }

    void Update()
    {
        if (moving)
        {
            Vector3 target = goingUp ? raisedPosition : startingPosition;

            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                target,
                moveSpeed * Time.deltaTime
            );

            if (transform.localPosition == target)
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
                }
            }
        }
    }

    public void SetDown()
    {
        moving = false;
        goingUp = false;
        canBeHit = false;

        transform.localPosition = startingPosition;

        IsDown = true;
        IsReady = false;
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

    public bool TryHit()
    {
        if (!canBeHit)
            return false;

        canBeHit = false;

        OnMoleHit?.Invoke();

        PopDown();

        return true;
    }
}

