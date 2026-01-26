using System;
using System.Collections.Generic;

namespace ApiVendas.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public DateTime Data { get; set; } = DateTime.UtcNow;
        public decimal Total { get; set; }
        public List<ItemPedido> Itens { get; set; } = new();
    }
}
