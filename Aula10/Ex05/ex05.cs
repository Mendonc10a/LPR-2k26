
using System;

class Produto
{
    public string nome;
    public double preco;
}

class Pedido
{
    public Produto produto;
    public int quantidade;

    public double CalcularTotal()
    {
        return produto.preco * quantidade;
    }
}

class Program
{
    static void Main()
    {
        Produto produto = new Produto();
        produto.nome = "Mouse";
        produto.preco = 50.00;

        Pedido pedido = new Pedido();
        pedido.produto = produto;
        pedido.quantidade = 2;

        Console.WriteLine("Produto: " + pedido.produto.nome);
        Console.WriteLine("Quantidade: " + pedido.quantidade);
        Console.WriteLine("Preço total: R$ " + pedido.CalcularTotal().ToString("F2"));
    }
}
