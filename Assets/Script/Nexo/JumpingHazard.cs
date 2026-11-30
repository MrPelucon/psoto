// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using UnityEngine;

// Herencia: obstáculo que salta y gira; su altura cambia durante la partida.
public sealed class JumpingHazard : MazeObject
{
    protected override void Animate(float seconds)
    {
        float height = Mathf.Abs(Mathf.Sin(seconds * 2.1f)) * 1.25f;
        transform.position = Origin + Vector3.up * height;
        transform.rotation = Quaternion.Euler(seconds * 55, seconds * 80, 0);
    }

    protected override void Interact() { Game.Penalize(10); }
}
