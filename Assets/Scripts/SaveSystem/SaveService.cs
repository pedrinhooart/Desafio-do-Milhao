using System;
using System.IO;
using UnityEngine;

namespace DesafioDoMilhao
{
    /// <summary>Offline JSON persistence. No network service or browser storage is used.</summary>
    public sealed class SaveService
    {
        private const string FileName = "desafio_do_milhao_save.json";
        private string SavePath => Path.Combine(Application.persistentDataPath, FileName);
        public bool Exists => File.Exists(SavePath);

        public SavedGame Load()
        {
            if (!Exists) return new SavedGame();
            try
            {
                var json = File.ReadAllText(SavePath);
                if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("Arquivo de salvamento vazio.");
                var data = JsonUtility.FromJson<SavedGame>(json);
                if (data == null) throw new InvalidDataException("JSON de salvamento inválido.");
                data.EnsureIntegrity();
                return data;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"O salvamento estava corrompido e foi ignorado: {exception.Message}");
                try
                {
                    var backup = SavePath + ".corrupt-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    File.Move(SavePath, backup);
                }
                catch { /* A jornada ainda pode começar com um arquivo novo. */ }
                return new SavedGame();
            }
        }

        public void Save(SavedGame data)
        {
            try
            {
                data.EnsureIntegrity();
                var path = SavePath;
                var temporary = path + ".tmp";
                File.WriteAllText(temporary, JsonUtility.ToJson(data, true));
                if (!File.Exists(path)) { File.Move(temporary, path); return; }
                try
                {
                    // Troca atômica: o save anterior nunca fica ausente, mesmo se o jogo fechar no meio da gravação.
                    File.Replace(temporary, path, null);
                }
                catch (PlatformNotSupportedException)
                {
                    File.Delete(path);
                    File.Move(temporary, path);
                }
            }
            catch (Exception exception)
            {
                Debug.LogError($"Não foi possível salvar a jornada: {exception.Message}");
            }
        }
    }
}
