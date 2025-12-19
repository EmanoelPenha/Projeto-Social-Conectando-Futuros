using System.Text.Json;
using COGNITA.Models;

namespace COGNITA.Services
{
    public class JsonDatabase
    {
        private readonly string _filePath;
        private readonly BackupService _backup;

        // lock global para leitura/escrita segura
        private static readonly object _lock = new();

        public JsonDatabase(
            IWebHostEnvironment env,
            IConfiguration config,
            BackupService backup)
        {
            // tenta ler configuração; se não existir, usa fallback para Data/questoes.json
            var relativePath = config["JsonDatabase:Path"];
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                // fallback seguro quando a configuração não estiver presente
                relativePath = "Data/questoes.json";
            }

            _filePath = Path.Combine(env.ContentRootPath, relativePath);
            _backup = backup;

            var dir = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir!);
        }

        public List<Questao> Carregar()
        {
            lock (_lock)
            {
                if (!File.Exists(_filePath))
                    return new List<Questao>();

                try
                {
                    var json = File.ReadAllText(_filePath);
                    return JsonSerializer.Deserialize<List<Questao>>(json)
                           ?? new List<Questao>();
                }
                catch
                {
                    // JSON corrompido → falha controlada
                    return new List<Questao>();
                }
            }
        }

        public void Salvar(List<Questao> lista)
        {
            lock (_lock)
            {
                _backup.CriarBackup(_filePath);

                var json = JsonSerializer.Serialize(
                    lista,
                    new JsonSerializerOptions { WriteIndented = true }
                );

                File.WriteAllText(_filePath, json);
            }
        }
    }
}
