// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using UnityEngine;

// Abstracción: todas las figuras interactivas comparten contexto y contrato.
// Las subclases implementan su propia animación y efecto (polimorfismo).
[RequireComponent(typeof(Collider))]
public abstract class MazeObject : MonoBehaviour
{
    protected MazeGame Game { get; private set; }
    protected Vector3 Origin { get; private set; }
    private float animationTime;

    public void Initialize(MazeGame game)
    {
        Game = game;
        Origin = transform.position;
        GetComponent<Collider>().isTrigger = true;
    }

    protected void Update()
    {
        if (Game == null || !Game.IsPlaying) return;
        animationTime += Time.deltaTime;
        Animate(animationTime);
    }

    protected void OnTriggerEnter(Collider other)
    {
        if (Game != null && Game.IsPlaying && other.GetComponent<MazePlayer>() != null)
            Interact();
    }

    protected abstract void Animate(float seconds);
    protected abstract void Interact();
}
