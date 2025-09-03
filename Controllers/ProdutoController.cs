using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using aula_api_27;
using aula_api_27.obj.Models;

namespace aula_api_27.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>()
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 3500 },
            new Produto { Id = 2, Nome = "Mouse", Preco = 150 }
        };

        // GET api/produtos
        [HttpGet("ObterTodosOsProdutos")]
        public ActionResult<IEnumerable<Produto>> GetTodos()
        {
            return Ok(produtos);
        }

        // GET api/produtos/1
        [HttpGet("{id}")]
        public ActionResult<Produto> GetPorId(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();
            return Ok(produto);
        }

        // POST api/produtos
        [HttpPost]
        public ActionResult<Produto> Criar(Produto novoProduto)
        {
            novoProduto.Id = produtos.Max(p => p.Id) + 1;
            produtos.Add(novoProduto);
            return CreatedAtAction(nameof(GetPorId), new { id = novoProduto.Id }, novoProduto);
        }

        // PUT api/produtos/1
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Produto produtoAtualizado)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();

            produto.Nome = produtoAtualizado.Nome;
            produto.Preco = produtoAtualizado.Preco;
            return NoContent();
        }

        // DELETE api/produtos/1
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();

            produtos.Remove(produto);
            return NoContent();
        }
    }
}