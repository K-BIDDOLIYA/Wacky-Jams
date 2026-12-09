using UnityEngine;
using UnityEngine.InputSystem;

public class Hammer : MonoBehaviour
{
    public Animator hammerAnimator;
    public Jam[] jams;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        foreach (Jam jam in jams)
        {
            jam.OnMoleHit += PlayWack;
        }
    }

    void Update()
    {
        Vector3 mousePosition = UnityEngine.InputSystem.Mouse.current.position.ReadValue();

        mousePosition.z = Mathf.Abs(
            mainCamera.transform.position.z - transform.position.z
        );

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(mousePosition);

        worldPosition.z = transform.position.z;

        transform.position = worldPosition;
    }

    void PlayWack()
    {
        hammerAnimator.SetTrigger("Wack");
    }

    void OnDestroy()
    {
        foreach (Jam jam in jams)
        {
            if (jam != null)
                jam.OnMoleHit -= PlayWack;
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}

