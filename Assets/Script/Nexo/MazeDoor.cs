// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using UnityEngine;

// Puerta corrediza: el mismo comportamiento sirve para atajos y salida.
[RequireComponent(typeof(BoxCollider))]
public sealed class MazeDoor : MonoBehaviour
{
    private MazeGame game;
    private Transform panel;
    private Vector3 closedPosition;
    private Vector3 destination;
    private bool isExit;
    private bool used;
    private const float Lift = 2.6f;

    public void Initialize(MazeGame owner, Transform barrier, bool exit, Vector3 target)
    {
        game = owner;
        panel = barrier;
        closedPosition = panel.localPosition;
        destination = target;
        isExit = exit;
        BoxCollider trigger = GetComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(1.8f, 2, 1.8f);
        trigger.center = Vector3.up * 0.7f;
    }

    private bool CanOpen => game != null && game.IsPlaying &&
        (isExit ? game.CanExit : GameSession.StageScore >= MazeGame.PortalPoints);

    private void Update()
    {
        if (panel == null) return;
        Vector3 target = closedPosition + Vector3.up * (CanOpen ? Lift : 0);
        // Si el puntaje vuelve a bajar, la autorización se revoca, pero la
        // puerta ya levantada no aplasta al jugador: solo se bloquea el paso lógico.
        if (CanOpen) panel.localPosition = Vector3.MoveTowards(panel.localPosition,
            target, 4 * Time.deltaTime);
    }

    private void OnTriggerStay(Collider other)
    {
        if (used || !CanOpen || panel.localPosition.y < closedPosition.y + Lift - 0.05f)
            return;
        MazePlayer player = other.GetComponent<MazePlayer>();
        if (player == null) return;
        if (isExit)
        {
            used = true;
            game.Advance();
        }
        else
        {
            player.Teleport(destination);
            game.Notify("Atajo utilizado");
        }
    }
}
