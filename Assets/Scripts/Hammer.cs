using UnityEngine;
using UnityEngine.InputSystem;

public class Hammer : MonoBehaviour
{
    public Animator animator;
    public Jam[] moles;

    void Start()
    {
        foreach (Jam jam in moles)
        {
            if (jam != null)
                jam.OnMoleHit += PlayAnimation;
        }

        Cursor.visible = true;
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Camera cam = Camera.main;

        if (cam == null)
            return;

        float distance = Mathf.Abs(transform.position.z - cam.transform.position.z);

        Vector3 worldPosition = cam.ScreenToWorldPoint(
            new Vector3(mousePosition.x, mousePosition.y, distance)
        );

        transform.position = new Vector3(
            worldPosition.x,
            worldPosition.y,
            transform.position.z
        );
    }

    void PlayAnimation()
    {
        if (animator != null)
            animator.SetTrigger("click");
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

