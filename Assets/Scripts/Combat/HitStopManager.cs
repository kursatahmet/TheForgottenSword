// The single Singleton in the scene; a component that applies a brief Time.timeScale=0 freeze
// (hit-stop / freeze-frame) to make a hit "feel" impactful. Because it uses WaitForSecondsRealtime
// it still runs in real time while timeScale=0.
// Written with the same "lazy, self-creating Singleton" pattern as QuestManager —
// it does not need to be manually added to a GameObject in the scene, the Instance is created automatically on first access.

using System.Collections;
using UnityEngine;

public class HitStopManager : MonoBehaviour
{
    private static HitStopManager instance;

    public static HitStopManager Instance
    {
        get
        {
            if (instance != null) return instance;

            instance = FindFirstObjectByType<HitStopManager>();
            if (instance != null) return instance;

            var go = new GameObject(nameof(HitStopManager));
            instance = go.AddComponent<HitStopManager>();
            return instance;
        }
    }

    private Coroutine activeRoutine;
    private float resumeTimeScale = 1f;

    public void DoHitStop(float duration)
    {
        if (activeRoutine == null)
            resumeTimeScale = Time.timeScale;

        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        activeRoutine = StartCoroutine(HitStopRoutine(duration));
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = resumeTimeScale;
        activeRoutine = null;
    }
}
