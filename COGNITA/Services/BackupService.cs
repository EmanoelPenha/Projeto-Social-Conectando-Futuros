namespace COGNITA.Services
{
    public class BackupService
    {
        private readonly string _backupDir;
        private const int LIMITE_BACKUPS = 10;

        public BackupService(IWebHostEnvironment env)
        {
            _backupDir = Path.Combine(env.ContentRootPath, "Backups");
            Directory.CreateDirectory(_backupDir);
        }

        public void CriarBackup(string arquivoOriginal)
        {
            if (!File.Exists(arquivoOriginal))
                return;

            var nome = Path.GetFileNameWithoutExtension(arquivoOriginal);
            var ext = Path.GetExtension(arquivoOriginal);
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            var destino = Path.Combine(
                _backupDir,
                $"{nome}_{timestamp}{ext}"
            );

            File.Copy(arquivoOriginal, destino, true);

            LimparBackupsAntigos(nome);
        }

        private void LimparBackupsAntigos(string nomeBase)
        {
            var arquivos = Directory.GetFiles(_backupDir, $"{nomeBase}_*")
                .Select(f => new FileInfo(f))
                .OrderByDescending(f => f.CreationTime)
                .ToList();

            if (arquivos.Count <= LIMITE_BACKUPS)
                return;

            foreach (var antigo in arquivos.Skip(LIMITE_BACKUPS))
                antigo.Delete();
        }
    }
}
