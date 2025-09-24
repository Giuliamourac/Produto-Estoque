using System;
using System.Reflection;

namespace ProdutoEstoque
{
    class Estoque
    {
        static void Main(string[] args)
        {
            Produto prod;
            double prodTotal = 0;

            prod = new Produto();

            Console.WriteLine("Bem-Vindo ao estoque! Pressione um botão para continuar...");
            Console.ReadKey();

            Console.WriteLine("Vamos fazer a entrada de um produto.");
            Console.Write("Digite o nome do produto:");
            prod.Nome = Console.ReadLine()!;
            Console.Write("Digite o preco do produto:");
            prod.Preco = Convert.ToDouble(Console.ReadLine()!);
            Console.Write("Digite a quantidade em estoque do produto:");
            prod.Quantidade = Convert.ToInt32(Console.ReadLine()!);
            prodTotal = prod.ValorTotalEmEstoque();
            Console.WriteLine($"Dados do produto: {prod.Nome}, R${prod.Preco}, {prod.Quantidade}, Total: R${prodTotal}.");

            Console.WriteLine("Digite o numero de produtos a serem adicionados ao estoque:");
            prod.Somar = Convert.ToInt32(Console.ReadLine()!);
            prod.AdicionarProdutos(prod.Somar);
           
            prodTotal = prod.ValorTotalEmEstoque();
            Console.WriteLine($"Dados atualizados: {prod.Nome}, R${prod.Preco}, {prod.Quantidade}, Total: R${prodTotal}.");


            Console.WriteLine("Digite o numero de produtos a serem removidos do estoque:");
            prod.Subtrair = Convert.ToInt32(Console.ReadLine()!);
            prod.RemoverProdutos(prod.Subtrair);
            prodTotal = prod.ValorTotalEmEstoque();
            Console.WriteLine($"Dados do atualizados: {prod.Nome}, R${prod.Preco}, {prod.Quantidade}, Total: R${prodTotal}.");
        }
    }
}