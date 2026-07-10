using UnityEngine;

public class Door2D : MonoBehaviour
{
    [SerializeField] string targetScene;
    [SerializeField] string targetSpawnPoint;

    void OnTriggerEnter2D(Collider2D other) // or OnTriggerEnter for 3D FPS doors
    {
        //if (other.CompareTag("Player"))
            //SceneLoader.Instance.LoadLevel(targetScene, targetSpawnPoint);
    }
}
