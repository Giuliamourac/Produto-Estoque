using System;
using System.Reflection;

namespace ProdutoEstoque
{
    class Estoque
    {
        static void Main(string[] args)
        {
            double prodTotal = 0;

            Console.WriteLine("Bem-Vindo ao estoque! Pressione um botão para continuar...");
            Console.ReadKey();

            Console.WriteLine("Vamos fazer a entrada de um produto.");
            Console.Write("Digite o nome do produto:");
            string nome = Console.ReadLine()!;
            Console.Write("Digite o preco do produto:");
            double preco = Convert.ToDouble(Console.ReadLine()!);
            Console.Write("Digite a quantidade em estoque do produto:");
            int quantidade = Convert.ToInt32(Console.ReadLine()!);

            Produto p = new Produto(nome, preco, quantidade);

            prodTotal = p.ValorTotalEmEstoque();
            Console.WriteLine($"Dados do produto: {p.Nome}, R${p.Preco}, {p.Quantidade}, Total: R${prodTotal}.");

            Console.WriteLine("Digite o numero de produtos a serem adicionados ao estoque:");
            p.Somar = Convert.ToInt32(Console.ReadLine()!);
            p.AdicionarProdutos(p.Somar);
           
            prodTotal = p.ValorTotalEmEstoque();
            Console.WriteLine($"Dados atualizados: {p.Nome}, R${p.Preco}, {p.Quantidade}, Total: R${prodTotal}.");


            Console.WriteLine("Digite o numero de produtos a serem removidos do estoque:");
            p.Subtrair = Convert.ToInt32(Console.ReadLine()!);
            p.RemoverProdutos(p.Subtrair);
            prodTotal = p.ValorTotalEmEstoque();
            Console.WriteLine($"Dados do atualizados: {p.Nome}, R${p.Preco}, {p.Quantidade}, Total: R${prodTotal}.");
        }
    }
}