using Azure;
using Microsoft.EntityFrameworkCore;
using ProjectApi.Data;
using ProjectApi.Dto.Autor;
using ProjectApi.Dto.Livro;
using ProjectApi.Models;
using System.Linq.Expressions;

namespace ProjectApi.Services.Livro
{
    public class LivroService : ILivroInterface
    {
        private readonly AppDbContext _Context;

        public LivroService(AppDbContext context)
        {
            _Context = context;
        }

        public AppDbContext Context { get; }

        public async Task<ResponseModel<LivroModel>> BuscarLivroPorId(int idLivro)
        {
            ResponseModel<LivroModel> response = new ResponseModel<LivroModel>();
            try
            {
                var livro = await _Context.Livros.FirstOrDefaultAsync(LivroBanco => LivroBanco.Id == idLivro);
                if (livro == null)
                {
                    response.Message = "Nenhum registro localizado";
                    return response;
                }

                response.Dados = livro;
                response.Message = "Livro localizado com sucesso!";
                return response;

            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }

        public async Task<ResponseModel<List<LivroModel>>> BuscarLivroPorIdAutor(int idAutor)
        {
            ResponseModel<List<LivroModel>> response = new ResponseModel<List<LivroModel>>();
            try
            {
                var livro = await _Context.Livros.Include(a => a.Autor).Where(livroBanco => livroBanco.Autor.Id == idAutor).ToListAsync();

                if (livro == null)
                {
                    response.Message = "Nenhum registro localizado";
                    return response;
                }

                response.Dados = livro;
                response.Message = "Livros localizado com sucesso!";
                return response;
            }

            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }
        public async Task<ResponseModel<List<LivroModel>>> CriarLivro(LivroCriacaoDto livroCriacaoDto)
        {
            ResponseModel<List<LivroModel>> response = new ResponseModel<List<LivroModel>>();

            try
            {
                var autor = await _Context.Autores.FirstOrDefaultAsync(autorBanco => autorBanco.Id == livroCriacaoDto.Autor.Id);

                if (autor == null)
                {
                    response.Message = "nenhum registro de autor localizado!";
                    return response;
                }
                var livro = new LivroModel
                {
                    Titulo = livroCriacaoDto.Titulo,
                    Autor = autor
                };

                _Context.Livros.Add(livro);
                await _Context.SaveChangesAsync();
                response.Dados = await _Context.Livros.Include(a => a.Autor).ToListAsync();
                return response;

            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }

        public async Task<ResponseModel<List<LivroModel>>> EditarLivro(LivroEdicaoDto livroEdicaoDto)
        {
            ResponseModel<List<LivroModel>> response = new ResponseModel<List<LivroModel>>();

            try
            {
                var livro = await _Context.Livros.Include(a => a.Autor).FirstOrDefaultAsync(livroBanco => livroBanco.Id == livroEdicaoDto.Id);
                var autor = await _Context.Autores.FirstOrDefaultAsync(autorBanco => autorBanco.Id == livroEdicaoDto.Autor.Id);

                if (autor == null)
                {
                    response.Message = "Nenhum registro de autor localizado!";
                    return response;
                }
                if (livro == null)
                {
                    response.Message = "Nenhum registro de livro localizado!";
                    return response;
                }
                livro.Titulo = livroEdicaoDto.Titulo;
                livro.Autor = autor;

                _Context.Livros.Update(livro);
                await _Context.SaveChangesAsync();
                response.Dados = await _Context.Livros.Include(a => a.Autor).ToListAsync();
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }

        public async Task<ResponseModel<List<LivroModel>>> ExcluirLivro(int idLivro)
        {
            ResponseModel<List<LivroModel>> response = new ResponseModel<List<LivroModel>>();
            try
            {
                var livro = await _Context.Livros.Include(a => a.Autor).FirstOrDefaultAsync(livroBanco => livroBanco.Id == idLivro);
                if (livro == null)
                {
                    response.Message = "Nenhum livro localizado!";
                    return response;
                }

                _Context.Livros.Remove(livro);
                await _Context.SaveChangesAsync();
                response.Dados = await _Context.Livros.ToListAsync();
                response.Message = "Livro removido com sucesso!";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }
        public async Task<ResponseModel<List<LivroModel>>> ListarLivros()
        {
            ResponseModel<List<LivroModel>> response = new ResponseModel<List<LivroModel>>();

            try
            {
                var livros = await _Context.Livros.Include(a => a.Autor).ToListAsync();
                response.Dados = livros;
                response.Message = "Todos os livros foram coletados!";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }
    }
}
