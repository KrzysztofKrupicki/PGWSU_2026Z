using UnityEngine;

public class HealZone : MonoBehaviour
{
    [SerializeField, Range(1, 100)]
    private int heal = 25;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth hp) && !hp.IsDead)
        {
            hp.Heal(heal);
            Destroy(gameObject);
        }
    }

    void OnDrawGizmos()
    {
        // Rysujemy dokładnie obszar triggera, a nie stały sześcian 1x1x1
        if (!TryGetComponent(out Collider col)) return;

        Gizmos.color = new Color(0, 1, 0, 0.4f);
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
