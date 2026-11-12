using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [SerializeField, Range(1, 100)]
    private int damage = 20;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth hp))
            hp.TakeDamage(damage);
    }

    void OnDrawGizmos()
    {
        // Rysujemy dokładnie obszar triggera, a nie stały sześcian 1x1x1
        if (!TryGetComponent(out Collider col)) return;

        Gizmos.color = new Color(1, 0, 0, 0.4f);
        if (col is BoxCollider box)
        {
            // Box obraca się razem z obiektem
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(box.center, box.size);
        }
        else
        {
            // Inne collidery (np. MeshCollider kolców) - prostopadłościan otaczający w świecie
            Gizmos.DrawCube(col.bounds.center, col.bounds.size);
        }
    }
}
