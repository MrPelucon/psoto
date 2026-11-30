// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Archivo JSON local: conserva todas las partidas, no solo la última.
public static class ScoreStore
{
    [Serializable]
    public class Record
    {
        public string nombre;
        public int puntaje;
        public string fecha;
        public float segundos;
        public bool completado;
    }

    [Serializable]
    public class History
    {
        public List<Record> partidas = new List<Record>();
    }

    public static string FilePath => Path.Combine(Application.persistentDataPath, "puntajes.json");

    public static History Load()
    {
        if (!File.Exists(FilePath)) return new History();
        History history = JsonUtility.FromJson<History>(File.ReadAllText(FilePath));
        if (history == null || history.partidas == null)
            throw new InvalidDataException("El historial no es válido.");
        return history;
    }

    public static void Save(Record record)
    {
        History history = Load();
        history.partidas.Add(record);
        Directory.CreateDirectory(Application.persistentDataPath);
        string temporary = FilePath + ".tmp";
        File.WriteAllText(temporary, JsonUtility.ToJson(history, true));
        if (File.Exists(FilePath))
            File.Replace(temporary, FilePath, null);
        else
            File.Move(temporary, FilePath);
    }

    public static List<Record> Ranking()
    {
        List<Record> records = Load().partidas;
        records.Sort((a, b) =>
        {
            int scoreOrder = b.puntaje.CompareTo(a.puntaje);
            return scoreOrder != 0 ? scoreOrder : a.segundos.CompareTo(b.segundos);
        });
        return records;
    }
}
