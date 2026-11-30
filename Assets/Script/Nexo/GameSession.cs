// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using UnityEngine;

// Estado compartido entre las dos escenas; no depende de objetos de la escena.
public static class GameSession
{
    public static string PlayerName { get; private set; }
    public static int Score { get; private set; }
    public static int StageStartScore { get; private set; }
    public static float Elapsed { get; private set; }
    public static bool Active { get; private set; }
    public static int StageScore => Score - StageStartScore;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        PlayerName = "";
        Score = StageStartScore = 0;
        Elapsed = 0;
        Active = false;
    }

    public static void Begin(string playerName)
    {
        Reset();
        PlayerName = playerName.Trim();
        Active = true;
    }

    public static void AddPoints(int points) { Score += points; }
    public static void Tick(float seconds) { Elapsed += seconds; }
    public static void NextStage() { StageStartScore = Score; }
    public static void End() { Active = false; }
}
