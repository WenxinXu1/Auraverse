using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartButtonUI : MonoBehaviour
{
    public void OnClick()
    {
        DiscardAllEnemiesAG discardAllEnemiesAG = new DiscardAllEnemiesAG();
        ActionSystem.Instance.Perform(discardAllEnemiesAG);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
