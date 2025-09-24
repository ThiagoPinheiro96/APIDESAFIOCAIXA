using APIDESAFIOCAIXA.Models;
using APIDESAFIOCAIXA.Repositorio.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIDESAFIOCAIXA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SimulaEmprestimo : ControllerBase
    {
        private readonly IProdutosBancariosRepositorio _ProdutosBancariosRepositorio;
        public SimulaEmprestimo(IProdutosBancariosRepositorio ProdutosBancariosRepositorio) 
        { 
            _ProdutosBancariosRepositorio = ProdutosBancariosRepositorio;
        }
        
        [HttpGet]
        public async Task<ActionResult<List<ProdutosBancarios>>> BuscarTodosOsProdutos()
        {
            List<ProdutosBancarios> Produtos = await _ProdutosBancariosRepositorio.BuscarTodosOsProdutos();
            return Ok(Produtos);
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<ProdutosBancarios>> BuscarPorId(int Id)
        {
            ProdutosBancarios Produtos = await _ProdutosBancariosRepositorio.BuscarPorID(Id);
            return Ok(Produtos);
        }

        [HttpPost]
        public async Task<ActionResult<ProdutosBancarios>> Cadastrar([FromBody] ProdutosBancarios produtosBancarios)
        {
            ProdutosBancarios produtos = await _ProdutosBancariosRepositorio.Adicionar(produtosBancarios);
            return Ok(produtos);
        }
    }

}
