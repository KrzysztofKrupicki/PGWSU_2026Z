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
        Gizmos.color = new Color(0, 1, 0, 0.4f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(Vector3.zero, Vector3.one);
    }
}
