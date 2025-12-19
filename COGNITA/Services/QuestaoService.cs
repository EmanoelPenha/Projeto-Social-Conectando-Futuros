using COGNITA.Models;
using System.Runtime.Intrinsics.Arm;

namespace COGNITA.Services
{
    public class QuestaoService
    {
        private readonly JsonDatabase _db;

        public QuestaoService(JsonDatabase db)
        {
            _db = db;
        }

        public List<Questao> Listar()
            => _db.Carregar();

        public Questao? ObterPorId(int id)
            => _db.Carregar().FirstOrDefault(x => x.Id == id);

        public void Criar(Questao q)
        {
            var lista = _db.Carregar();

            q.Id = lista.Any() ? lista.Max(x => x.Id) + 1 : 1;
            q.DataCriacao = DateTime.Now;
            q.Tags = q.Tags
            .Select(t => t.Trim().ToLower())
            .Distinct()
            .ToList();



            lista.Add(q);
            _db.Salvar(lista);
        }

        public bool PodeEditar(Questao q, string userId, bool isAdmin)
            => q.AutorId == userId || isAdmin;

        public bool Atualizar(Questao nova, string userId, bool isAdmin)
        {
            var lista = _db.Carregar();
            var atual = lista.FirstOrDefault(x => x.Id == nova.Id);
            if (atual == null) return false;

            if (!PodeEditar(atual, userId, isAdmin))
                throw new UnauthorizedAccessException();

            atual.Titulo = nova.Titulo;
            atual.Conteudo = nova.Conteudo;
            atual.Tags = nova.Tags;

            _db.Salvar(lista);
            return true;
        }

        public void Remover(int id)
        {
            var lista = _db.Carregar();
            var item = lista.FirstOrDefault(x => x.Id == id);
            if (item == null) throw new Exception();

            lista.Remove(item);
            _db.Salvar(lista);
        }
        public List<Questao> Buscar(string? termo, string? tag, string? autor, string ordem = "recentes")
        {
            var lista = _db.Carregar();

            if (!string.IsNullOrWhiteSpace(termo))
            {
                termo = termo.ToLower();
                lista = lista.Where(q =>
                    q.Titulo.ToLower().Contains(termo) ||
                    q.Conteudo.ToLower().Contains(termo)
                ).ToList();
            }

            if (!string.IsNullOrWhiteSpace(tag))
            {
                tag = tag.ToLower();
                lista = lista.Where(q =>
                    q.Tags != null && q.Tags.Any(t => t.ToLower() == tag)
                ).ToList();
            }

            if (!string.IsNullOrWhiteSpace(autor))
            {
                lista = lista.Where(q => q.Autor == autor).ToList();
            }

            lista = ordem switch
            {
                "antigas" => lista.OrderBy(q => q.DataCriacao).ToList(),
                "titulo" => lista.OrderBy(q => q.Titulo).ToList(),
                _ => lista.OrderByDescending(q => q.DataCriacao).ToList()
            };

            return lista;
        }


    }
}
