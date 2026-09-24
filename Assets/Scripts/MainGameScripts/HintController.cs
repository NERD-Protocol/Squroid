using System.Collections;
using UnityEngine;

public class HintController : MonoBehaviour
{
    [Header("Привязка подсказок")]
    [SerializeField] private SpriteRenderer hint;
    [Header("Скорость появления")]
    [SerializeField] private float fadeInTimer = 0.5f;

    private void Awake()
    {
        SetAlpha(0);
    }
    public void ShowHint(float time)
    {
        StopAllCoroutines();
        StartCoroutine(Sequence(time));
    }

    private IEnumerator Sequence(float time)
    {
        yield return Fade(1f);
        yield return new WaitForSeconds(time);
        yield return Fade(0f);
    }

    private IEnumerator Fade(float fade)
    {
        float from = hint.color.a;
        float t = 0;
        while (t < 1f)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / fadeInTimer);
            SetAlpha(Mathf.Lerp(from, fade, t));
            yield return null;
        }
    }

    private void SetAlpha(float a) => hint.color = new Color(1f, 1f, 1f, a);
}
