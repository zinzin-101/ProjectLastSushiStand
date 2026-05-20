using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageChanger : MonoBehaviour
{
    private SceneIndexManager sceneIndexManager;
    private GameManager gameManager;

    private void Awake()
    {
        sceneIndexManager = FindObjectOfType<SceneIndexManager>();
        gameManager = FindObjectOfType<GameManager>();
    }

    private void LateUpdate()
    {
        if (gameManager.WinCheck)
        {
            int lastSceneIndex = sceneIndexManager.GetLastSceneIndex();
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex;
            sceneIndexManager.SetLastSceneIndex(nextSceneIndex);
        }

    }

    void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.TryGetComponent(out PlayerMovement plrScript))
        {
            gameManager.WinCheck = true;            
        }
    }
}
