using System;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Reflection.Metadata.Ecma335;

class Produto
{
    public string Nome;
    public double Preco = 0;

    public int Quantidade = 0;

    public Produto(string nome, double preco, int quantidade)
    {
        Nome = nome;
        Preco = preco;
        Quantidade = quantidade;
    }

    public int Somar = 0;
    public int Subtrair = 0;

    public double ValorTotalEmEstoque()
    {
        double precoTotal = Quantidade * Preco;

        return precoTotal;
    }

    public void AdicionarProdutos(int quantidade)
    {
        Quantidade = Quantidade + Somar;
    }

    public void RemoverProdutos(int quantidade)
    {
        Quantidade = Quantidade - Subtrair;
    }
}
