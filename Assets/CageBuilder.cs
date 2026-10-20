using UnityEngine;

public class CageBuilder : MonoBehaviour
{
    public PhysicsMaterial material;          // Unity 2022 i starsze: PhysicMaterial
    public Material wallMaterial;             // opcjonalnie, kolor œcian
    public Vector3 size = new Vector3(6f, 9f, 4f);   // szerokoœæ, wysokoœæ, g³êbokoœæ wnêtrza
    public float wallThickness = 1f;
    public float cameraMargin = 1.25f;        // zapas na licznik u góry ekranu

    // wnêtrze klatki, z którego korzysta GameManager
    public static Bounds Inner { get; private set; }

    void Awake()
    {
        Inner = new Bounds(Vector3.zero, size);
        BuildWalls();
        FitCamera();
    }

    void BuildWalls()
    {
        float t = wallThickness;
        Vector3 s = size;

        // lewa / prawa
        CreateWall("Lewa", new Vector3(-(s.x + t) / 2f, 0, 0), new Vector3(t, s.y + 2 * t, s.z + 2 * t), true);
        CreateWall("Prawa", new Vector3((s.x + t) / 2f, 0, 0), new Vector3(t, s.y + 2 * t, s.z + 2 * t), true);
        // pod³oga / sufit
        CreateWall("Podloga", new Vector3(0, -(s.y + t) / 2f, 0), new Vector3(s.x + 2 * t, t, s.z + 2 * t), true);
        CreateWall("Sufit", new Vector3(0, (s.y + t) / 2f, 0), new Vector3(s.x + 2 * t, t, s.z + 2 * t), true);
        // ty³ (widoczny) i przód (niewidoczny, tylko collider)
        CreateWall("Tyl", new Vector3(0, 0, (s.z + t) / 2f), new Vector3(s.x + 2 * t, s.y + 2 * t, t), true);
        CreateWall("Przod", new Vector3(0, 0, -(s.z + t) / 2f), new Vector3(s.x + 2 * t, s.y + 2 * t, t), false);
    }

    void CreateWall(string wallName, Vector3 pos, Vector3 scale, bool visible)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = wallName;
        wall.transform.SetParent(transform);
        wall.transform.position = pos;
        wall.transform.localScale = scale;

        wall.GetComponent<Collider>().sharedMaterial = material;

        MeshRenderer r = wall.GetComponent<MeshRenderer>();
        r.enabled = visible;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // œciany nie zaciemniaj¹ wnêtrza
        if (wallMaterial != null) r.sharedMaterial = wallMaterial;
    }

    void FitCamera()
    {
        Camera cam = Camera.main;
        cam.orthographic = false;

        float tanHalf = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float distH = (size.y / 2f) / tanHalf;
        float distW = (size.x / 2f) / (tanHalf * cam.aspect);
        float dist = Mathf.Max(distH, distW) * cameraMargin;

        cam.transform.position = new Vector3(0, 0, -size.z / 2f - dist);
        cam.transform.rotation = Quaternion.identity;
    }
}