// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Orquestación: reglas de juego, ciclo de partida, HUD y resultado.
// La geometría, la persistencia, el audio y el control viven en clases separadas.
public sealed class MazeGame : MonoBehaviour
{
    [SerializeField] private int stage = 1;
    [SerializeField] private GameObject coinPrefab, rotatingPrefab, jumpingPrefab;
    public const int PortalPoints = 25;
    private const float CriticalTime = 20;
    private enum State { Menu, Playing, Transition, Finished }
    private State state;
    private MazeAudio audioSystem;
    private MazePlayer player;
    private MazeCamera cameras;
    private float remaining, nextPenalty, noticeUntil;
    private string playerName = "", notice = "", saveMessage = "";
    private bool won, saved;
    private ScoreStore.Record finalRecord;
    private List<ScoreStore.Record> ranking = new List<ScoreStore.Record>();
    private GUIStyle title, label, small, centered, button;
    private int Goal => stage == 1 ? 60 : 75;
    private float Limit => stage == 1 ? 120 : 105;
    public bool IsPlaying => state == State.Playing;
    public bool CanExit => IsPlaying && GameSession.StageScore >= Goal && remaining > 0;

    private void Start()
    {
        if (stage == 2 && !GameSession.Active)
        {
            SceneManager.LoadScene("Laberinto01");
            return;
        }

        MazeLayout layout = new MazeLayout(this, stage);
        layout.Build(coinPrefab, rotatingPrefab, jumpingPrefab);
        player = layout.CreatePlayer();
        cameras = gameObject.AddComponent<MazeCamera>();
        cameras.Initialize(player.transform, layout.Center, layout.Width, layout.Depth);
        player.Initialize(this, cameras);
        gameObject.AddComponent<AudioListener>();
        audioSystem = gameObject.AddComponent<MazeAudio>();
        audioSystem.Initialize();
        remaining = Limit;
        if (stage == 1)
        {
            GameSession.Reset();
            state = State.Menu;
        }
        else BeginStage();
    }

    private void BeginStage()
    {
        state = State.Playing;
        remaining = Limit;
        audioSystem.Begin();
        Notify("Consigue puntos y alcanza la salida dorada");
    }

    private void Update()
    {
        if (!IsPlaying) return;
        float elapsed = Mathf.Min(Time.deltaTime, remaining);
        remaining -= elapsed;
        GameSession.Tick(elapsed);
        audioSystem.Critical(remaining <= CriticalTime && remaining > 0);
        if (remaining <= 0) Finish(false);
    }

    public void Collect(int points)
    {
        if (!IsPlaying) return;
        GameSession.AddPoints(points);
        audioSystem.Collect();
        Notify("+" + points + " puntos");
    }

    public void Penalize(int points)
    {
        // Impide penalizar varias veces en el mismo impacto físico.
        if (!IsPlaying || Time.time < nextPenalty) return;
        nextPenalty = Time.time + 0.55f;
        GameSession.AddPoints(-points);
        audioSystem.Penalty();
        Notify("-" + points + " puntos");
    }

    public void Notify(string message)
    {
        notice = message;
        noticeUntil = Time.time + 2.5f;
        if (message == "Atajo utilizado") audioSystem.Passage();
    }

    public void Advance()
    {
        if (!CanExit) return;
        if (stage == 2) { Finish(true); return; }
        state = State.Transition;
        audioSystem.Stop();
        GameSession.NextStage();
        SceneManager.LoadScene("Laberinto02");
    }

    private void Finish(bool victory)
    {
        if (!IsPlaying) return;
        state = State.Finished;
        won = victory;
        audioSystem.Stop();
        GameSession.End();
        finalRecord = new ScoreStore.Record
        {
            nombre = GameSession.PlayerName,
            puntaje = GameSession.Score,
            fecha = DateTime.Now.ToString("o"),
            segundos = GameSession.Elapsed,
            completado = victory
        };
        SaveResult();
    }

    private void SaveResult()
    {
        if (saved) return;
        try
        {
            ScoreStore.Save(finalRecord);
            saved = true;
            saveMessage = "Resultado guardado en puntajes.json";
        }
        catch (Exception error)
        {
            saveMessage = "No se pudo guardar. Puedes reintentar.";
            Debug.LogError("Error al guardar puntaje: " + error.Message);
        }
        if (saved)
        {
            try { ranking = ScoreStore.Ranking(); }
            catch (Exception error) { Debug.LogWarning(error.Message); }
        }
    }

    private void SetupStyles()
    {
        if (title != null) return;
        title = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        title.normal.textColor = Color.white;
        label = new GUIStyle(GUI.skin.label) { fontSize = 19, wordWrap = true };
        label.normal.textColor = Color.white;
        small = new GUIStyle(label) { fontSize = 15 };
        centered = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter };
        button = new GUIStyle(GUI.skin.button) { fontSize = 19, fontStyle = FontStyle.Bold };
    }

    private void OnGUI()
    {
        if (audioSystem == null) return;
        SetupStyles();
        float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 1280 * scale) / 2,
            (Screen.height - 720 * scale) / 2, 0), Quaternion.identity, Vector3.one * scale);
        if (state == State.Menu) DrawMenu();
        else if (state == State.Playing) DrawHud();
        else if (state == State.Finished) DrawResult();
        GUI.matrix = previous;
    }

    private void DrawMenu()
    {
        GUI.Box(new Rect(290, 105, 700, 500), "");
        GUI.Label(new Rect(320, 125, 640, 65), "LABERINTO · NEXO", title);
        GUI.Label(new Rect(340, 200, 600, 70),
            "Recorre dos laberintos, recoge monedas y abre las salidas antes de que termine el tiempo.", centered);
        GUI.Label(new Rect(390, 290, 500, 28), "Nombre del jugador", label);
        playerName = GUI.TextField(new Rect(390, 325, 500, 38), playerName, 40);
        GUI.Label(new Rect(340, 385, 600, 65),
            "WASD / flechas: mover   |   TAB: teclado / ratón\nC: cambiar cámara   |   Ratón: clic en el destino", centered);
        GUI.enabled = !string.IsNullOrWhiteSpace(playerName);
        if (GUI.Button(new Rect(470, 478, 340, 55), "Comenzar partida", button))
        {
            GameSession.Begin(playerName);
            BeginStage();
        }
        GUI.enabled = true;
        GUI.Label(new Rect(340, 550, 600, 30), "Moneda +25  ·  Muro -5  ·  Obstáculo -10", centered);
    }

    private void DrawHud()
    {
        GUI.Box(new Rect(20, 15, 1240, 104), "");
        GUI.Label(new Rect(35, 24, 350, 30), "NEXO  |  Escenario " + stage + "/2", label);
        GUI.Label(new Rect(35, 58, 350, 30), "Jugador: " + GameSession.PlayerName, small);
        GUI.Label(new Rect(400, 24, 350, 30), "Puntaje total: " + GameSession.Score, label);
        GUI.Label(new Rect(400, 58, 380, 30), "Nivel: " + GameSession.StageScore + " / " + Goal +
            "   |   Atajo: " + PortalPoints, small);
        Color old = GUI.contentColor;
        if (remaining <= CriticalTime) GUI.contentColor = new Color(1, 0.35f, 0.28f);
        GUI.Label(new Rect(810, 24, 410, 30), "Tiempo restante: " + Clock(remaining), label);
        GUI.contentColor = old;
        GUI.Label(new Rect(810, 58, 410, 30), "Tiempo utilizado: " + Clock(GameSession.Elapsed), small);
        GUI.Label(new Rect(35, 87, 1200, 25), CanExit ?
            "Salida habilitada: puerta dorada" : "Salida cerrada: alcanza el puntaje antes del límite", small);
        GUI.Box(new Rect(20, 644, 1240, 58), "");
        GUI.Label(new Rect(35, 653, 1210, 40),
            "TAB: " + (player.MouseMode ? "Ratón (clic)" : "Teclado (WASD / flechas)") +
            "   |   C: " + (cameras.IsOverhead ? "Cenital" : "Seguimiento") +
            "   |   Dorado: salida   Verde: atajo   Rojo: peligro", small);
        if (Time.time < noticeUntil)
            GUI.Label(new Rect(390, 125, 500, 45), notice, centered);
    }

    private void DrawResult()
    {
        GUI.Box(new Rect(270, 55, 740, 610), "");
        GUI.Label(new Rect(290, 72, 700, 62), won ? "¡LABERINTO COMPLETADO!" : "TIEMPO AGOTADO", title);
        GUI.Label(new Rect(310, 145, 660, 90), "Jugador: " + finalRecord.nombre +
            "\nPuntaje: " + finalRecord.puntaje + "   |   Tiempo: " + Clock(finalRecord.segundos) +
            "\n" + finalRecord.fecha.Substring(0, 10), centered);
        GUI.Label(new Rect(310, 245, 660, 35), saveMessage, centered);
        if (!saved && GUI.Button(new Rect(480, 288, 320, 40), "Reintentar guardado", button)) SaveResult();
        GUI.Label(new Rect(310, 340, 660, 32), "Mejores puntajes locales", centered);
        for (int i = 0; i < Mathf.Min(5, ranking.Count); i++)
        {
            ScoreStore.Record record = ranking[i];
            GUI.Label(new Rect(365, 380 + i * 32, 550, 30),
                (i + 1) + ". " + record.nombre + "  ·  " + record.puntaje + " pts  ·  " + Clock(record.segundos), small);
        }
        if (GUI.Button(new Rect(470, 565, 340, 55), "Nueva partida", button))
        {
            GameSession.Reset();
            SceneManager.LoadScene("Laberinto01");
        }
    }

    private static string Clock(float seconds)
    {
        int total = Mathf.CeilToInt(Mathf.Max(0, seconds));
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }
}
