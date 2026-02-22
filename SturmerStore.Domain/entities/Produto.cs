using SturmerStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SturmerStore.Domain.entities
{
    public class Produto : BaseEntity
    {
        public string Nome { get; set; }
        public TipoProdutoEnum Tipo { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public int Status { get; set; }
        
        
    }
}
