// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using UnityEngine;

// Control alternable. La física se modifica únicamente en FixedUpdate.
[RequireComponent(typeof(Rigidbody))]
public sealed class MazePlayer : MonoBehaviour
{
    private const float Speed = 5.5f;
    private Rigidbody body;
    private MazeGame game;
    private MazeCamera views;
    private Vector3 direction;
    private Vector3 mouseTarget;
    private bool hasTarget;
    public bool MouseMode { get; private set; }

    public void Initialize(MazeGame owner, MazeCamera cameras)
    {
        game = owner;
        views = cameras;
        body = GetComponent<Rigidbody>();
        body.constraints = RigidbodyConstraints.FreezeRotation;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    private void Update()
    {
        if (game == null || !game.IsPlaying) { direction = Vector3.zero; return; }
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            MouseMode = !MouseMode;
            hasTarget = false;
        }
        if (Input.GetKeyDown(KeyCode.C)) views.Toggle();
        if (!MouseMode)
        {
            direction = Vector3.ClampMagnitude(new Vector3(
                Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")), 1);
            return;
        }

        // Un clic fija el destino sobre el plano del suelo; mantener pulsado lo actualiza.
        if (Input.GetMouseButton(0))
        {
            Ray ray = views.Current.ScreenPointToRay(Input.mousePosition);
            Plane floor = new Plane(Vector3.up, Vector3.zero);
            if (floor.Raycast(ray, out float distance))
            {
                mouseTarget = ray.GetPoint(distance);
                hasTarget = true;
            }
        }
        Vector3 delta = mouseTarget - body.position;
        delta.y = 0;
        direction = hasTarget ? Vector3.ClampMagnitude(delta * 3, 1) : Vector3.zero;
        if (delta.sqrMagnitude < 0.04f) { hasTarget = false; direction = Vector3.zero; }
    }

    private void FixedUpdate()
    {
        if (body == null) return;
        Vector3 movement = game.IsPlaying ? direction * Speed : Vector3.zero;
        body.velocity = new Vector3(movement.x, body.velocity.y, movement.z);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (game == null || !game.IsPlaying) return;
        // Los contactos laterales son paredes/puertas; el suelo no penaliza.
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (Mathf.Abs(collision.GetContact(i).normal.y) < 0.55f)
            {
                game.Penalize(5);
                break;
            }
        }
    }

    public void Teleport(Vector3 position)
    {
        body.position = position;
        body.velocity = Vector3.zero;
        direction = Vector3.zero;
        hasTarget = false;
    }
}
