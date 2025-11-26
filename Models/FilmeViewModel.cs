using Microsoft.AspNetCore.Mvc.Rendering;
using WebFilmes.Model;

namespace WebFilmes.Models
{
    public class FilmeViewModel
    {
        private List<Filme>? filmes = null;
        private SelectList? generos = null;
        public List<Filme> Filmes {
            get => filmes!;
            set => filmes = value;
        }
        public SelectList Generos
        {
            get => generos!;
            set => generos = value; 
        }

        public string NomeFilme { get; set; } = string.Empty;

        public string Genero {  get; set; } = string.Empty;
    }
}
