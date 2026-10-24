using UnityEngine;

public class Block : Breakable
{
    [SerializeField, Tooltip("Umowna gęstość: masa = gęstość * objętość")]
    private float density = 2f;

    protected override void Awake()
    {
        base.Awake();
        UpdateMass();
    }

    public void UpdateMass()
    {
        Vector3 s = transform.lossyScale;
        rb.mass = density * s.x * s.y * s.z;
    }
}
