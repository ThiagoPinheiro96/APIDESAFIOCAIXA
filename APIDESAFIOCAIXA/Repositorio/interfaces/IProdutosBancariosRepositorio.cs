using APIDESAFIOCAIXA.Models;

namespace APIDESAFIOCAIXA.Repositorio.interfaces
{
    public interface IProdutosBancariosRepositorio
    {
        Task<List<ProdutosBancarios>> BuscarTodosOsProdutos();
        Task<ProdutosBancarios> BuscarPorID(int id);
        Task<ProdutosBancarios> Adicionar(ProdutosBancarios produtos);
        Task<ProdutosBancarios> Atualizar(ProdutosBancarios produtos, int id);
        Task<bool> Apagar(int id);
    }
}
