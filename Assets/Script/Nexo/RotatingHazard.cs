// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using UnityEngine;

// Herencia: obstáculo que gira y descuenta puntos al contacto.
public sealed class RotatingHazard : MazeObject
{
    protected override void Animate(float seconds)
    {
        transform.rotation = Quaternion.Euler(20, seconds * 100, 25);
    }

    protected override void Interact() { Game.Penalize(10); }
}
