// Component on a prefab that manages a single combat text that rises upward and slowly fades out.
// Instantiated by FloatingCombatTextSpawner and started with Play(); destroys itself when the animation ends.

using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class FloatingCombatText : MonoBehaviour
{
    [SerializeField] private float riseDistance = 1f;
    [SerializeField] private float duration = 1f;

    private TMP_Text label;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    public void Play(string text, Color color)
    {
        label.text = text;
        label.color = color;
        StartCoroutine(AnimateRoutine());
    }

    private IEnumerator AnimateRoutine()
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + Vector3.up * riseDistance;
        Color baseColor = label.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.position = Vector3.Lerp(startPos, endPos, t);
            label.color = new Color(baseColor.r, baseColor.g, baseColor.b, Mathf.Lerp(1f, 0f, t));
            yield return null;
        }

        Destroy(gameObject);
    }
}
