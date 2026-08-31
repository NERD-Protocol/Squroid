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
        StartCoroutine(Respawn());
    }

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
