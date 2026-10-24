using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))]
public class Launcher : MonoBehaviour
{
    [SerializeField] 
    private Rigidbody projectilePrefab;
    [SerializeField, Tooltip("Punkt wylotu - dziecko wyrzutni")]
    private Transform muzzle;

    [Header("Celowanie")]
    [SerializeField, Range(0f, 80f)] private float pitch = 20f;      // kąt w pionie [°]
    [SerializeField, Range(-45f, 45f)] private float yaw = 0f;       // kąt w poziomie [°]
    [SerializeField, Range(1f, 300f)] private float impulse = 40f;   // [N·s]
    [SerializeField] private float aimSpeed = 30f;                   // [°/s]
    [SerializeField] private float powerSpeed = 20f;                 // [N·s na sekundę]

    [Header("Strzały")]
    [SerializeField, Range(1, 20)] private int maxShots = 3;
    [SerializeField] private float projectileLifetime = 15f;
    [SerializeField, Tooltip("Poniżej tej wysokości pocisk jest usuwany (wypadł poza scenę)")]
    private float projectileFallLimit = -3f;

    [Header("Trajektoria")]
    [SerializeField, Range(10, 100)] private int trajectoryPoints = 40;
    [SerializeField] private float trajectoryStep = 0.05f;           // [s] między punktami

    private LineRenderer line;

    public int ShotsLeft { get; private set; }
    public Rigidbody LastProjectile { get; private set; }

    void Awake() => line = GetComponent<LineRenderer>();

    void Start() => ResetShots();

    void Update()
    {
        // Pocisk poza sceną spadałby bez końca i nigdy nie zasnął (sędzia czekałby maxWait)
        if (LastProjectile != null && LastProjectile.position.y < projectileFallLimit)
            Destroy(LastProjectile.gameObject);

        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // Strzałki (yaw/pitch)
        if (kb.leftArrowKey.isPressed)
            yaw -= aimSpeed * Time.deltaTime;

        if (kb.rightArrowKey.isPressed)
            yaw += aimSpeed * Time.deltaTime;

        if (kb.upArrowKey.isPressed)
            pitch += aimSpeed * Time.deltaTime;

        if (kb.downArrowKey.isPressed)
            pitch -= aimSpeed * Time.deltaTime;

        // W/S - siła impulsu
        if (kb.wKey.isPressed)
            impulse += powerSpeed * Time.deltaTime;

        if (kb.sKey.isPressed)
            impulse -= powerSpeed * Time.deltaTime;

        // Ograniczenia wartości
        yaw = Mathf.Clamp(yaw, -45f, 45f);
        pitch = Mathf.Clamp(pitch, 0f, 80f);
        impulse = Mathf.Clamp(impulse, 1f, 300f);

        transform.rotation = Quaternion.Euler(-pitch, yaw, 0f);   // minus: dodatni kąt wokół X pochyla w dół
        DrawTrajectory();

        if (kb.spaceKey.wasPressedThisFrame) Fire();
    }

    [ContextMenu("TEST / Strzał")]
    public void Fire()
    {
        if (ShotsLeft <= 0) { Debug.Log("Brak strzałów"); return; }
        ShotsLeft--;

        Rigidbody p = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        p.AddForce(muzzle.forward * impulse, ForceMode.Impulse); 
        Destroy(p.gameObject, projectileLifetime);
        LastProjectile = p;

        Debug.Log($"Strzał: J = {impulse:0} N·s, v0 = {impulse / p.mass:0.0} m/s, zostało {ShotsLeft}");
    }

    public void ResetShots() => ShotsLeft = maxShots;

    private void DrawTrajectory()
    {
        Vector3 p0 = muzzle.position;
        Vector3 v0 = muzzle.forward * (impulse / projectilePrefab.mass);   // ?v = J / m
        Vector3 g = Physics.gravity;

        line.positionCount = trajectoryPoints;
        for (int i = 0; i < trajectoryPoints; i++)
        {
            float t = i * trajectoryStep;
            Vector3 p = p0 + v0 * t + 0.5f * g * t * t;
            line.SetPosition(i, p);
        }
    }
}