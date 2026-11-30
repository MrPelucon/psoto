// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using UnityEngine;

// Herencia: una moneda gira, otorga puntos y se deshabilita definitivamente.
public sealed class PointPickup : MazeObject
{
    [SerializeField] private int points = 25;
    private bool collected;

    protected override void Animate(float seconds)
    {
        transform.Rotate(0, 100 * Time.deltaTime, 0, Space.World);
        transform.position = Origin + Vector3.up * (0.12f * Mathf.Sin(seconds * 3));
    }

    protected override void Interact()
    {
        if (collected) return;
        collected = true;
        Game.Collect(points);
        gameObject.SetActive(false);
    }
}
