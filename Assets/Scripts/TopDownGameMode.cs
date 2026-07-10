using UnityEngine;
using Unity.Cinemachine;

public class TopDownGameMode : MonoBehaviour
{
    [SerializeField] GameObject playerPrefab;
    [SerializeField] Transform spawnPoint;
    [SerializeField] CinemachineCamera vcam; // reference the one already in this scene

    void Start()
    {
        var player = Instantiate(playerPrefab, spawnPoint.position, Quaternion.identity);
        vcam.Follow = player.transform;
    }
}
