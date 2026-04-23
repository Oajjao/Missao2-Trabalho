using System;

namespace Missao2_App
{
    class Program
    {
        public string nome;
        public int idade;
        public double altura;
        public decimal saldo;
        public char inicialDoNome;
        public bool ativo;

        static void Main(string[] args)
        {
            Program program = new Program();

            Console.WriteLine("Digite seu nome: ");
            program.nome = Console.ReadLine();

            Console.WriteLine("Digite sua idade: ");
            program.idade = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite sua altura: ");
            program.altura = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite seu saldo: ");
            program.saldo = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Digite a inicial do seu nome: ");
            program.inicialDoNome = char.Parse(Console.ReadLine());

            Console.WriteLine("Você está ativo? (true/false): ");
            program.ativo = bool.Parse(Console.ReadLine());

            var idadeDaqui5Anos = program.idade + 5;
            var dobroDaAltura = program.altura * 2;
            var maiorDeIdade = program.idade >= 18;
            var dataAtual = DateTime.Now;

            Console.WriteLine("--- Ficha do Usuário ---");
            Console.WriteLine($"Nome: {program.nome}");
            Console.WriteLine($"Inicial: {program.inicialDoNome}");
            Console.WriteLine($"Idade: {program.idade}");
            Console.WriteLine($"Altura: {program.altura}");
            Console.WriteLine($"Saldo: {program.saldo}");
            Console.WriteLine($"Ativo: {program.ativo}");
            Console.WriteLine($"Data/hora atual: {dataAtual}");

            Console.WriteLine("--- Cálculos ---");
            Console.WriteLine($"Idade daqui a 5 anos: {idadeDaqui5Anos}");
            Console.WriteLine($"Dobro da altura: {dobroDaAltura}");
            Console.WriteLine($"Maior de idade: {maiorDeIdade}");
        }
    }
}
