using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMainConrol : MonoBehaviour
{
    private void OnEnable()
    {
        PlayerHealthManager.Death += ResetGame;
    }
    private void OnDisable()
    {
        PlayerHealthManager.Death -= ResetGame;
    }

    private void ResetGame()
    {
       Respawn();
    }

    private void Respawn()
    {
        FadeManager.instance.LoadNewScene(SceneHint.SceneHintStatus.Game);
    }
}
