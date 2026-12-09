using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSpawn : MonoBehaviour
{
    public static string nextSpawnId = "";

    private static readonly List<SceneSpawn> allSpawnPoints = new List<SceneSpawn>();
    private static bool listenerRegistered = false;
    public string spawnId;

    void OnEnable()
    {
        if (!allSpawnPoints.Contains(this))
        {
            allSpawnPoints.Add(this);
        }

        if (!listenerRegistered)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            listenerRegistered = true;
        }
    }

    void OnDisable()
    {
        allSpawnPoints.Remove(this);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (string.IsNullOrEmpty(nextSpawnId)) return;

        SceneSpawn target = null;
        foreach (var point in allSpawnPoints)
        {
            if (point != null && point.gameObject.scene == scene && point.spawnId == nextSpawnId)
            {
                target = point;
                break;
            }
        }

        if (target != null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                if (player.TryGetComponent<Rigidbody2D>(out var rb))
                {
                    rb.linearVelocity = Vector2.zero;
                    rb.position = target.transform.position;
                }
                else
                {
                    player.transform.position = target.transform.position;
                }
            }
        }
        nextSpawnId = "";
    }
}
