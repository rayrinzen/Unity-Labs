using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tile2048 : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text valueText;

    private Coroutine scaleCoroutine;

    public void SetReferencesIfMissing()
    {
        if (background == null)
            background = GetComponent<Image>();

        if (valueText == null)
            valueText = GetComponentInChildren<TMP_Text>();
    }

    public void SetValue(int value)
    {
        SetReferencesIfMissing();

        valueText.text =
            value == 0 ? "" : value.ToString();

        background.color = GetTileColor(value);

        if (value <= 4)
        {
            valueText.color =
                new Color32(119, 110, 101, 255);
        }
        else
        {
            valueText.color =
                new Color32(249, 246, 242, 255);
        }

        if (value >= 1024)
            valueText.fontSize = 42;

        else if (value >= 128)
            valueText.fontSize = 48;

        else
            valueText.fontSize = 55;

        transform.localScale = Vector3.one;
    }

    public void PlaySpawnAnimation()
    {
        StartScaleAnimation(
            Vector3.zero,
            Vector3.one,
            0.14f);
    }

    public void PlayMergeAnimation()
    {
        if (scaleCoroutine != null)
            StopCoroutine(scaleCoroutine);

        scaleCoroutine =
            StartCoroutine(MergeAnimation());
    }

    private void StartScaleAnimation(
        Vector3 from,
        Vector3 to,
        float duration)
    {
        if (scaleCoroutine != null)
            StopCoroutine(scaleCoroutine);

        scaleCoroutine =
            StartCoroutine(
                ScaleAnimation(from, to, duration));
    }

    private IEnumerator ScaleAnimation(
        Vector3 from,
        Vector3 to,
        float duration)
    {
        transform.localScale = from;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t =
                Mathf.Clamp01(elapsed / duration);

            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localScale =
                Vector3.Lerp(from, to, t);

            yield return null;
        }

        transform.localScale = to;
        scaleCoroutine = null;
    }

    private IEnumerator MergeAnimation()
    {
        Vector3 normalScale = Vector3.one;

        Vector3 largeScale =
            Vector3.one * 1.18f;

        float halfDuration = 0.08f;

        float elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    elapsed / halfDuration);

            transform.localScale =
                Vector3.Lerp(
                    normalScale,
                    largeScale,
                    t);

            yield return null;
        }

        elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    elapsed / halfDuration);

            transform.localScale =
                Vector3.Lerp(
                    largeScale,
                    normalScale,
                    t);

            yield return null;
        }

        transform.localScale = normalScale;
        scaleCoroutine = null;
    }

    private Color32 GetTileColor(int value)
    {
        switch (value)
        {
            case 0:
                return new Color32(
                    205, 193, 180, 255);

            case 2:
                return new Color32(
                    238, 228, 218, 255);

            case 4:
                return new Color32(
                    237, 224, 200, 255);

            case 8:
                return new Color32(
                    242, 177, 121, 255);

            case 16:
                return new Color32(
                    245, 149, 99, 255);

            case 32:
                return new Color32(
                    246, 124, 95, 255);

            case 64:
                return new Color32(
                    246, 94, 59, 255);

            case 128:
                return new Color32(
                    237, 207, 114, 255);

            case 256:
                return new Color32(
                    237, 204, 97, 255);

            case 512:
                return new Color32(
                    237, 200, 80, 255);

            case 1024:
                return new Color32(
                    237, 197, 63, 255);

            case 2048:
                return new Color32(
                    237, 194, 46, 255);

            default:
                return new Color32(
                    60, 58, 50, 255);
        }
    }
}