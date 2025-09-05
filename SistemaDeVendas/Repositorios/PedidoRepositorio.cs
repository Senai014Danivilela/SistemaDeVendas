using Microsoft.EntityFrameworkCore;
using SistemaDeVendas.Data;
using SistemaDeVendas.Models;
using SistemaDeVendas.Repositorios.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaDeVendas.Repositorios
{
    public class PedidoRepositorio : IPedidoRepositorio
    {
        private readonly SistemaDeVendasDbContext _dbContext;

        public PedidoRepositorio(SistemaDeVendasDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PedidoModel> Adicionar(PedidoModel pedido)
        {
            await _dbContext.Pedidos.AddAsync(pedido);
            await _dbContext.SaveChangesAsync();
            return pedido;
        }

        public async Task<bool> Apagar(int id)
        {
            PedidoModel pedidoPorId = await BuscarPorId(id);
            if (pedidoPorId == null)
                throw new Exception("Pedido não encontrado");

            _dbContext.Pedidos.Remove(pedidoPorId);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<PedidoModel> Atualizar(PedidoModel pedido, int id)
        {
            PedidoModel pedidoPorId = await BuscarPorId(id);
            if (pedidoPorId == null)
                throw new Exception($"Pedido com Id {id} não encontrado.");

            pedidoPorId.Status = pedido.Status;
            pedidoPorId.UsuarioId = pedido.UsuarioId;

            await _dbContext.SaveChangesAsync();
            return pedidoPorId;
        }

        public async Task<PedidoModel> BuscarPorId(int id)
        {
            return await _dbContext.Pedidos
                .Include(p => p.Produtos) // carrega produtos relacionados
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<PedidoModel>> BuscarTodosPedidos()
        {
            return await _dbContext.Pedidos
                .Include(p => p.Produtos)
                .ToListAsync();
        }
    }
}
