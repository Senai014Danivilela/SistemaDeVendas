using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaDeVendas.Models;
using SistemaDeVendas.Repositorios.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaDeVendas.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoRepositorio _pedidoRepositorio;

        public PedidoController(IPedidoRepositorio pedidoRepositorio)
        {
            _pedidoRepositorio = pedidoRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<PedidoModel>>> BuscarTodosPedidos()
        {
            var pedidos = await _pedidoRepositorio.BuscarTodosPedidos();
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PedidoModel>> BuscarPorId(int id)
        {
            var pedido = await _pedidoRepositorio.BuscarPorId(id);
            return Ok(pedido);
        }

        [HttpPost]
        public async Task<ActionResult<PedidoModel>> Adicionar([FromBody] PedidoModel pedidoModel)
        {
            var pedido = await _pedidoRepositorio.Adicionar(pedidoModel);
            return Ok(pedido);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PedidoModel>> Atualizar(int id, [FromBody] PedidoModel pedidoModel)
        {
            pedidoModel.Id = id;
            var pedido = await _pedidoRepositorio.Atualizar(pedidoModel, id);
            return Ok(pedido);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Apagar(int id)
        {
            var apagado = await _pedidoRepositorio.Apagar(id);
            return Ok(apagado);
        }
    }
}
