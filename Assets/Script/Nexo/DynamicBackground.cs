// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using UnityEngine;

// Movimiento decorativo independiente de los objetos que modifican el score.
public sealed class DynamicBackground : MonoBehaviour
{
    private void Update()
    {
        transform.Rotate(0, 9 * Time.deltaTime, 0);
        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).Rotate(15 * Time.deltaTime, 25 * Time.deltaTime, 0);
    }
}
