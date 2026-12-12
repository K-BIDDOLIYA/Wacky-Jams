using UnityEngine;
using UnityEngine.InputSystem;

public class Hammer : MonoBehaviour
{
    public Animator animator;
    public Jam[] moles;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            Debug.LogError("Hammer Animator is missing!");

        foreach (Jam jam in moles)
        {
            if (jam != null)
            {
                jam.OnMoleHit += PlayAnimation;
                Debug.Log("Connected to Jam: " + jam.name);
            }
        }
    }


    void PlayAnimation()
    {
        Debug.Log("Hammer received hit event!");

        if (animator != null)
            animator.SetTrigger("click");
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
    

    void OnDestroy()
    {
        foreach (Jam jam in moles)
        {
            if (jam != null)
                jam.OnMoleHit -= PlayAnimation;
        }
    }
}

