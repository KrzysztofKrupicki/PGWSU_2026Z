using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Breakable : MonoBehaviour
{
    [SerializeField, Tooltip("Impuls [N*s], powyżej którego obiekt pęka")]
    private float strength = 6f;

    [SerializeField, Tooltip("Czas [s] po pojawieniu się, w którym uderzenia są ignorowane")] private float graceTime = 0.5f;

    protected Rigidbody rb;
    private float spawnTime;
    private bool broken;

    public bool IsBroken => broken;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        spawnTime = Time.time;
    }

    void OnCollisionEnter(Collision c)
    {
        if (Time.time - spawnTime < graceTime) return;

        float j = c.impulse.magnitude;
        if (j > strength)
        {
            Debug.Log($"[{name}] pękł od {c.gameObject.name}, J = {j:0.00} N·s");
            Break();
        }
    }

    public void Break()
    {
        if (broken) return;
        broken = true;
        OnBreak();
        Destroy(gameObject);
    }

    protected virtual void OnBreak() { }


    [ContextMenu("TEST / Pęknij")]
    private void TestBreak() => Break();
}
