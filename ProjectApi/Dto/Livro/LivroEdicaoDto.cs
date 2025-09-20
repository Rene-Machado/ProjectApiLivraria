using ProjectApi.Dto.vinculo;
using ProjectApi.Models;

namespace ProjectApi.Dto.Livro
{
    public class LivroEdicaoDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public AutorVinuloDto Autor { get; set; }
    }
}
