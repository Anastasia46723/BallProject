using UnityEngine;

public class FinishScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<BallScript>() == null) return;

        Debug.Log("¡Has ganado!");
        Time.timeScale = 0f;                   
    }
}