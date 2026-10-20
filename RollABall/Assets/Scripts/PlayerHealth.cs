using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Range(1, 200)]
    [Tooltip("Maksymalna liczba punktów życia")]
    private int maxHealth = 100;

    [SerializeField]
    private int health;

    private Renderer rend;

    public bool IsDead => health <= 0;

    public int Health
    {
        get => health;
        private set
        {
            value = Mathf.Clamp(value, 0, maxHealth);
            health = value;
            UpdateColor();
            Debug.Log($"[{name}] HP: {health}/{maxHealth}");

            if (IsDead) Die();
        }
    }

    void Awake()
    {
        rend = GetComponent<Renderer>();
    }

    void Start()
    {
        Health = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;
        if (invulnerable) return;
        Health -= amount;
        if (!IsDead) StartCoroutine(InvulnerabilityRoutine());
    }

    public void Heal(int amount)
    {
        if (IsDead) return;
        Health += amount;
    }

    private void UpdateColor()
    {
        float t = (float)health / maxHealth;
        if (rend == null) return;
        rend.material.color = Color.Lerp(Color.red, Color.green, t);
    }

    private void Die()
    {
        Debug.Log($"[{name}] GAME OVER");
        GetComponent<PlayerController>().enabled = false;
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
    }

    [ContextMenu("TEST / Obrażenia -10")]
    private void TestDamage10() => TakeDamage(10);

    [ContextMenu("TEST / Obrażenia -250")]
    private void TestDamage250() => TakeDamage(250);

    [ContextMenu("TEST / Leczenie +25")]
    private void TestHeal25() => Heal(25);

    [ContextMenu("TEST / Reset")]
    private void TestReset()
    {
        Health = maxHealth;
        GetComponent<PlayerController>().enabled = true;
    }

    [SerializeField]
    private float invulnerableTime = 1f;
    private bool invulnerable;

    private System.Collections.IEnumerator InvulnerabilityRoutine()
    {
        invulnerable = true;

        // miganie - przez invulnerableTime co 0.1 s przełączaj rend.enabled
        for (float t = 0; t < invulnerableTime; t += 0.1f)
        {
            rend.enabled = !rend.enabled;
            yield return new WaitForSeconds(0.1f);
        }
        rend.enabled = true;
        invulnerable = false;
    }
}
