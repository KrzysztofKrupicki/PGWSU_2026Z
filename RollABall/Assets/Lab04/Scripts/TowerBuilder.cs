using UnityEngine;

public class TowerBuilder : MonoBehaviour
{
    [SerializeField, Tooltip("Materiał kolejnych pięter (cyklicznie)")]
    private Block[] floorPrefabs;
    [SerializeField] private Target targetPrefab;

    [SerializeField, Range(1, 8)] private int floors = 3;
    [SerializeField, Range(1f, 4f)] private float span = 2f;    // rozstaw osi filarów [m]
    [SerializeField] private Vector3 pillarSize = new Vector3(0.3f, 1.5f, 1f);
    [SerializeField, Range(0.1f, 0.6f)] private float beamHeight = 0.3f;

    void Start() => Build();

    [ContextMenu("Przebuduj wieżę")]
    public void Build()
    {
        Clear();
        float y = 0f;   // wysokość podłogi bieżącego piętra

        for (int i = 0; i < floors; i++)
        {
            Block prefab = floorPrefabs[i % floorPrefabs.Length];

            // filary
            float py = y + pillarSize.y / 2f;
            SpawnBlock(prefab, new Vector3(-span / 2f, py, 0f), pillarSize, $"P{i}_Filar_L");
            SpawnBlock(prefab, new Vector3(span / 2f, py, 0f), pillarSize, $"P{i}_Filar_P");

            // cel na srodku pietra
            Target target = Instantiate(targetPrefab, transform);
            target.name = $"P{i}_Cel";

            float radius = target.transform.localScale.x / 2f;
            target.transform.localPosition = new Vector3(0f, y + radius, 0f);
            target.transform.localRotation = Quaternion.identity;

            // belka (strop na filarach)
            y += pillarSize.y;
            Vector3 beamSize = new Vector3(span + pillarSize.x, beamHeight, pillarSize.z);
            SpawnBlock(prefab, new Vector3(0f, y + beamHeight / 2f, 0f), beamSize, $"P{i}_Belka");
            y += beamHeight;
        }

        // przekazanie pozycji i skali do PhysX
        Physics.SyncTransforms();
        // uśpienie wieży, aby cele sie nie stoczyly po stworzeniu
        foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>())
            rb.Sleep();
    }

    private void SpawnBlock(Block prefab, Vector3 localPos, Vector3 size, string blockName)
    {
        Block b = Instantiate(prefab, transform);
        b.name = blockName;
        b.transform.localPosition = localPos;
        b.transform.localRotation = Quaternion.identity;
        b.transform.localScale = size;
        b.UpdateMass();
    }

    private void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }
    }
}