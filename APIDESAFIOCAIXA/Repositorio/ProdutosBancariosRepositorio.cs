using APIDESAFIOCAIXA.Data;
using APIDESAFIOCAIXA.Models;
using APIDESAFIOCAIXA.Repositorio.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace APIDESAFIOCAIXA.Repositorio
{
    public class ProdutosBancariosRepositorio : IProdutosBancariosRepositorio
    {

        private readonly ProdutosBancariosDBContex _DBContex;
        public ProdutosBancariosRepositorio(ProdutosBancariosDBContex ProdutosBancariosDBContex)
        {
            _DBContex = ProdutosBancariosDBContex;
        }
        public async Task<List<ProdutosBancarios>> BuscarTodosOsProdutos()
        {
            return await _DBContex.Produtos.ToListAsync();
        }

        public async Task<ProdutosBancarios> BuscarPorID(int Id)
        {
            return _DBContex.Produtos.FirstOrDefault(x => x.Id == Id);
        }


        public async Task<ProdutosBancarios> Adicionar(ProdutosBancarios produtos)
        {
            await _DBContex.Produtos.AddAsync(produtos);
            await _DBContex.SaveChangesAsync();

            return produtos;
        }

        public async Task<ProdutosBancarios> Atualizar(ProdutosBancarios produtos, int Id)
        {
            ProdutosBancarios ProdutosporID = await BuscarPorID(Id);

            if (ProdutosporID != null)
            {
                throw new Exception($"Usuário para o ID: {Id} não foi encontrado.");
            }
      
            ProdutosporID.Nome = produtos.Nome;
            ProdutosporID.TaxaJurosAnual = produtos.TaxaJurosAnual;
            ProdutosporID.PrazoMaximoMeses = produtos.PrazoMaximoMeses;

            _DBContex.Produtos.Update(ProdutosporID);
            await _DBContex.SaveChangesAsync();

            return ProdutosporID;

        }
        public async Task<bool> Apagar(int Id)
        {
            ProdutosBancarios ProdutosporID = await BuscarPorID(Id);

            if (ProdutosporID != null)
            {
                throw new Exception($"Usuário para o ID: {Id} não foi encontrado.");
            }
            
            _DBContex.Produtos.Remove(ProdutosporID);
            await _DBContex.SaveChangesAsync();

            return true;
        }      

    }
}
