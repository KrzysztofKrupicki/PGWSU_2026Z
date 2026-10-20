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
        Gizmos.color = new Color(1, 0, 0, 0.4f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(Vector3.zero, Vector3.one);
    }
}
