

using SturmerStore.Domain.entities;
using SturmerStore.Domain.Enums;

var Xbacon = new Produto();
var Xsalada = new Produto();
var cocaCola = new Produto();

Xbacon.Nome = "X-Bacon";
Xbacon.Descricao = "Hambúrguer com bacon, queijo, alface e tomate";
Xbacon.Preco = 25.00m;
Xbacon.Tipo = TipoProdutoEnum.Sanduiche;
Xbacon.DataInclusao = DateTime.Now;

Xsalada.Nome = "X-Salada";
Xsalada.Descricao = "Hambúrguer com queijo, alface e tomate";
Xsalada.Preco = 22.00m; 
