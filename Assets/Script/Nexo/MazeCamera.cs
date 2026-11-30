// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using UnityEngine;

// Dos cámaras reales. Vista cercana de seguimiento y vista cenital completa.
public sealed class MazeCamera : MonoBehaviour
{
    private Camera follow;
    private Camera overhead;
    private Transform player;
    private Vector3 center;
    private float width, depth;
    public Camera Current => overhead.enabled ? overhead : follow;
    public bool IsOverhead => overhead.enabled;

    public void Initialize(Transform target, Vector3 mapCenter, float mapWidth, float mapDepth)
    {
        player = target;
        center = mapCenter;
        width = mapWidth;
        depth = mapDepth;
        follow = CreateCamera("Cámara seguimiento");
        overhead = CreateCamera("Cámara cenital");
        overhead.orthographic = true;
        overhead.transform.SetPositionAndRotation(center + Vector3.up * 45,
            Quaternion.Euler(90, 0, 0));
        overhead.enabled = false;
        LateUpdate();
    }

    private Camera CreateCamera(string cameraName)
    {
        GameObject obj = new GameObject(cameraName);
        obj.transform.SetParent(transform, false);
        Camera camera = obj.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.farClipPlane = 150;
        return camera;
    }

    public void Toggle()
    {
        bool useOverhead = !overhead.enabled;
        follow.enabled = !useOverhead;
        overhead.enabled = useOverhead;
    }

    private void LateUpdate()
    {
        if (player == null) return;
        follow.transform.position = player.position + new Vector3(0, 13, -9);
        follow.transform.LookAt(player.position);
        overhead.orthographicSize = Mathf.Max(depth / 2 + 5, (width / 2 + 5) /
            Mathf.Max(0.1f, overhead.aspect));
        float wave = (Mathf.Sin(Time.time * 0.35f) + 1) * 0.5f;
        Color background = Color.Lerp(new Color(0.025f, 0.07f, 0.13f),
            new Color(0.14f, 0.035f, 0.21f), wave);
        follow.backgroundColor = overhead.backgroundColor = background;
    }
}
