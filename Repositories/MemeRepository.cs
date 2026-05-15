using Atividade_MVC.Contexts;
using Atividade_MVC.Models;

namespace Atividade_MVC.Repositories
{
    public class MemeRepository
    {
        private readonly FenomenoDbContext _context;

        public MemeRepository(FenomenoDbContext context)
        {
            _context = context;
        }

        public List<MemeSupremo> ListarTudo()
        {
            return _context.Memes.ToList();
        }

        public void SalvarLenda(MemeSupremo novoMeme)
        {
            _context.Memes.Add(novoMeme);
            _context.SaveChanges();
        }
    }
}