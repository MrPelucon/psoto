// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using UnityEngine;

// Los mapas son editables como texto: # muro, S inicio, C moneda, R giro,
// J salto, A atajo, B destino del atajo y E salida.
public sealed class MazeLayout
{
    private const float Cell = 3;
    private readonly MazeGame game;
    private readonly Transform root;
    private readonly Material wall, floor, gold, danger, portal, playerMaterial, decoration;
    private readonly string[] map;
    public Vector3 StartPosition { get; private set; }
    public Vector3 Center => new Vector3((map[0].Length - 1) * Cell / 2, 0, (map.Length - 1) * Cell / 2);
    public float Width => map[0].Length * Cell;
    public float Depth => map.Length * Cell;

    private static readonly string[] First =
    {
        "#########",
        "#S.C#..E#",
        "#.#.#.#.#",
        "#C#...#C#",
        "#.###.#.#",
        "#..R..#.#",
        "#.#.#.#.#",
        "#A.C#JCB#",
        "#########"
    };

    private static readonly string[] Second =
    {
        "###########",
        "#S.C#..C.E#",
        "#.#.#.###.#",
        "#C#...#...#",
        "#.###.#.#C#",
        "#..J..#.#.#",
        "#.#.###.#.#",
        "#A.C.R.C.B#",
        "###########"
    };

    public MazeLayout(MazeGame owner, int stage)
    {
        game = owner;
        root = new GameObject("Geometría del laberinto").transform;
        root.SetParent(owner.transform, false);
        map = stage == 1 ? First : Second;
        wall = MaterialOf(stage == 1 ? new Color(0.10f, 0.37f, 0.50f) : new Color(0.34f, 0.16f, 0.51f));
        floor = MaterialOf(new Color(0.12f, 0.17f, 0.23f));
        gold = MaterialOf(new Color(1, 0.72f, 0.12f));
        danger = MaterialOf(new Color(0.95f, 0.20f, 0.26f));
        portal = MaterialOf(new Color(0.18f, 0.92f, 0.65f));
        playerMaterial = MaterialOf(new Color(0.20f, 0.80f, 1));
        decoration = MaterialOf(new Color(0.28f, 0.46f, 0.69f));
    }

    private static Material MaterialOf(Color color)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.color = color;
        return material;
    }

    private GameObject Cube(string name, Vector3 position, Vector3 scale, Material material, bool solid = true)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(root, false);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        if (!solid) obj.GetComponent<Collider>().enabled = false;
        return obj;
    }

    private Vector3 Position(int x, int z) => new Vector3(x * Cell, 0, (map.Length - 1 - z) * Cell);

    private Vector3 Find(char symbol)
    {
        for (int z = 0; z < map.Length; z++)
            for (int x = 0; x < map[z].Length; x++)
                if (map[z][x] == symbol) return Position(x, z);
        throw new System.InvalidOperationException("Símbolo ausente: " + symbol);
    }

    public void Build(GameObject coin, GameObject rotating, GameObject jumping)
    {
        Cube("Suelo", Center - Vector3.up * 0.25f, new Vector3(Width, 0.5f, Depth), floor);
        for (int z = 0; z < map.Length; z++)
        for (int x = 0; x < map[z].Length; x++)
        {
            Vector3 position = Position(x, z);
            switch (map[z][x])
            {
                case '#':
                    Cube("Muro", position + Vector3.up * 0.75f, new Vector3(Cell, 1.5f, Cell), wall);
                    break;
                case 'S': StartPosition = position + Vector3.up * 0.55f; break;
                case 'C': Spawn(coin, position + Vector3.up * 0.62f, new Vector3(0.65f, 0.65f, 0.28f), gold); break;
                case 'R': Spawn(rotating, position + Vector3.up * 0.58f, new Vector3(1.1f, 0.9f, 0.65f), danger); break;
                case 'J': Spawn(jumping, position + Vector3.up * 0.48f, Vector3.one * 0.85f, danger); break;
                case 'A': CreateDoor(position, false, Find('B') + Vector3.up * 0.55f); break;
                case 'B': Cube("Destino del atajo", position + Vector3.up * 0.015f, new Vector3(2.1f, 0.03f, 2.1f), portal, false); break;
                case 'E': CreateDoor(position, true, Vector3.zero); break;
            }
        }
        CreateBackground();
        GameObject sun = new GameObject("Luz del laberinto");
        sun.transform.SetParent(root, false);
        sun.transform.rotation = Quaternion.Euler(48, -30, 0);
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.42f, 0.45f, 0.54f);
    }

    private void Spawn(GameObject prefab, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = Object.Instantiate(prefab, position, Quaternion.identity, root);
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        obj.GetComponent<MazeObject>().Initialize(game);
    }

    private void CreateDoor(Vector3 position, bool exit, Vector3 destination)
    {
        GameObject gate = new GameObject(exit ? "Salida" : "Atajo");
        gate.transform.SetParent(root, false);
        gate.transform.position = position;
        GameObject slab = Cube("Panel corredizo", position + Vector3.up * 0.9f,
            new Vector3(2.85f, 1.8f, 0.38f), exit ? gold : portal);
        slab.transform.SetParent(gate.transform, true);
        // El lado de acceso es visible mediante el piso y dos postes.
        Cube("Marca de puerta", position + Vector3.up * 0.015f,
            new Vector3(2.8f, 0.03f, 2.8f), exit ? gold : portal, false);
        gate.AddComponent<MazeDoor>().Initialize(game, slab.transform, exit, destination);
    }

    private void CreateBackground()
    {
        GameObject ring = new GameObject("Fondo dinámico");
        ring.transform.SetParent(root, false);
        ring.transform.position = Center;
        float radius = Mathf.Max(Width, Depth) * 0.75f;
        for (int i = 0; i < 20; i++)
        {
            float angle = i * Mathf.PI * 2 / 20;
            Vector3 position = Center + new Vector3(Mathf.Cos(angle) * radius, 1.5f, Mathf.Sin(angle) * radius);
            GameObject star = Cube("Figura de fondo", position, new Vector3(0.65f, 2, 0.65f), decoration, false);
            star.transform.SetParent(ring.transform, true);
            star.transform.rotation = Quaternion.Euler(35, i * 20, 40);
        }
        ring.AddComponent<DynamicBackground>();
    }

    public MazePlayer CreatePlayer()
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.name = "Jugador";
        obj.transform.SetParent(root, false);
        obj.transform.position = StartPosition;
        obj.transform.localScale = Vector3.one * 0.85f;
        obj.GetComponent<Renderer>().sharedMaterial = playerMaterial;
        obj.AddComponent<Rigidbody>();
        return obj.AddComponent<MazePlayer>();
    }
}
