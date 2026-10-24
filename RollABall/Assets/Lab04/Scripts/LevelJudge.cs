using System.Collections;
using UnityEngine;

public class LevelJudge : MonoBehaviour
{
    [SerializeField] private Launcher launcher;
    [SerializeField] private TowerBuilder tower;
    [SerializeField, Tooltip("Maks. czas czekania na uspokojenie sceny [s]")]
    private float maxWait = 10f;

    private bool judging;

    // GetComponentsInChildren pomija obiekty nieaktywne (patrz TowerBuilder.Clear)
    public int TargetsLeft => tower.GetComponentsInChildren<Target>().Length;

    void Update()
    {
        if (judging) return;
        if (TargetsLeft == 0 || launcher.ShotsLeft == 0)
            StartCoroutine(Judge());
    }

    private IEnumerator Judge()
    {
        judging = true;
        Debug.Log("Czekam, aż scena się uspokoi...");

        float t = 0f;
        // czekaj klatka po klatce (yield return null), dopóki scena nie śpi
        while (!SceneAsleep() && t < maxWait)
        {
            yield return null;
            t += Time.deltaTime;
        }

        int left = TargetsLeft;
        if (left == 0)
            Debug.Log($"<color=yellow>WYGRANA! Gwiazdki: {Mathf.Min(3, 1 + launcher.ShotsLeft)}</color>");
        else
            Debug.Log($"<color=red>PRZEGRANA - zostało celów: {left}</color>");
    }

    private bool SceneAsleep()
    {
        foreach (Rigidbody rb in tower.GetComponentsInChildren<Rigidbody>())
            if (!rb.IsSleeping()) return false;

        // sprawdź też ostatni pocisk - uwaga, launcher.LastProjectile może być null (jeszcze nie strzelano albo pocisk został już zniszczony)
        if (launcher.LastProjectile != null && !launcher.LastProjectile.IsSleeping())
            return false;
        return true;
    }

    [ContextMenu("TEST / Czy scena śpi?")]
    private void TestAsleep() => Debug.Log($"Scena śpi: {SceneAsleep()}, celów: {TargetsLeft}");

    [ContextMenu("TEST / Nowa runda")]
    private void NewRound()
    {
        StopAllCoroutines();
        judging = false;
        tower.Build();
        launcher.ResetShots();
    }
}