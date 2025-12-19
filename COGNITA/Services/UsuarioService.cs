using System.Security.Cryptography;
using System.Text;
using COGNITA.Models;
using Newtonsoft.Json;

namespace COGNITA.Services
{
    public class UsuarioService
    {
        private readonly string _caminho = "Data/usuarios.json";

        public List<Usuario> Carregar()
        {
            if (!File.Exists(_caminho)) return new List<Usuario>();
            var json = File.ReadAllText(_caminho);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Usuario>>(json)
                ?? new List<Usuario>();
        }

        public void Salvar(List<Usuario> users)
        {
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(users, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(_caminho, json);
        }

        public string Hash(string senha)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(senha));
            return Convert.ToBase64String(bytes);
        }

        public Usuario? Autenticar(string email, string senha)
        {
            var lista = Carregar();
            var hash = Hash(senha);
            return lista.FirstOrDefault(u => u.Email == email && u.SenhaHash == hash);
        }

        public Usuario Registrar(string nome, string email, string senha)
        {
            var lista = Carregar();
            if (lista.Any(u => u.Email == email))
                throw new Exception("Email já cadastrado.");

            var usuario = new Usuario
            {
                Id = Guid.NewGuid().ToString(),
                Nome = nome,
                Email = email,
                SenhaHash = Hash(senha),
                IsAdmin = false
            };


            lista.Add(usuario);
            Salvar(lista);

            return usuario;
        }
    }
}
