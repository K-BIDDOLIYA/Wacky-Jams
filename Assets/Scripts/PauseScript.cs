using UnityEngine;

public class PauseScript : MonoBehaviour
{
  bool _isPaused = false;
  void Update()
  {
    Time.timeScale = (Input.GetKeyDown(KeyCode.Escape) ? 1 : 0) + (_isPaused ? 1 : 0);
  } 
}
