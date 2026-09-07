using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeManager : MonoBehaviour
{
    public static FadeManager instance;
    [SerializeField] private Image blackFade;
    [SerializeField] private float fadeTime = 1.0f;

    private bool busy = false;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        blackFade.raycastTarget = false;
        blackFade.color = new Color(0, 0, 0, 0);
    }

    public void LoadNewScene(SceneHint.SceneHintStatus scene)
    {
        if (!busy)
            StartCoroutine(LoadWithFade(scene));
    }
    public IEnumerator FadeIn() => Fade(1f);
    public IEnumerator FadeOut() => Fade(0f);

    private IEnumerator LoadWithFade(SceneHint.SceneHintStatus scene)
    {
        busy = true;
        blackFade.raycastTarget = true;
        yield return FadeIn();
        SceneManager.LoadScene((int)scene, LoadSceneMode.Single);
        yield return FadeOut();
        blackFade.raycastTarget = false;
        busy = false;
    }

    private IEnumerator Fade(float value)
    {
        float currentValue = blackFade.color.a;
        float t = 0;
        while (t < 1)
        {
            t = Mathf.Min(1f, t + Time.deltaTime * fadeTime);
            blackFade.color = new Color(0, 0, 0, Mathf.Lerp(currentValue, value, t));
            yield return null;
        }

    }
}
