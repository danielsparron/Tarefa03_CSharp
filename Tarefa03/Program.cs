using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarefa03
{
    internal class Program
    {
        // Exercicio01
        public static void Atividade01()
        {
            int idade;
            Console.Write("Digite a sua idade em anos: ");
            idade = int.Parse(Console.ReadLine());

            if (idade >= 16)
            {
                Console.WriteLine("Você pode votar!");
            }
            else
            {
                Console.WriteLine("Não poderá votar ainda!");
            }
            Console.ReadKey(); 
        }

        // Exercicio 02
        public static void Atividade02()
        {
            string nome;
            Console.Write("Qual o seu nome: ");
            nome = Console.ReadLine().ToLower();

            if (nome != "andreia")
            {
                Console.WriteLine("Você é um aluno!"); 
            }
            else
            {
                Console.WriteLine("Você é professor!"); 
            }
            Console.ReadKey();
        }

        // Exercicio 03
        public static void Atividade03()
        {
            double salario, aumento37,aumento42;
            Console.Write("Por favor, digite o seu salario: ");
            salario = double.Parse(Console.ReadLine());
            aumento37 = salario * 0.37;
            aumento42 = salario * 0.42; 

            if (salario < 1000) {
                Console.WriteLine($"Seu novo salario teve um aumento de 37%, agora é R${salario + aumento37}"); 
            }
            else if (salario >= 1000) 
            {
                Console.WriteLine($"Seu novo salario teve um aumento de 42%, agora é R${salario + aumento42}");
            }
            else
            {
                Console.WriteLine("Comando inválido, tente novamente!"); 
            }
            Console.ReadKey(); 
        }

        // Exercicio 04
        public static void Atividade04()
        {
            double saldo,dinheiro;
            dinheiro = 1000;
            Console.Write("Digite o quanto você deseja sacar (Saldo atual R$1000): ");
            saldo = double.Parse(Console.ReadLine());

            if (saldo > dinheiro)
            {
                Console.WriteLine($"Saldo indisponivel para o saque, você tentou sacar R${saldo}"); 
            }
            else
            {
                Console.WriteLine($"Saque realizado com sucesso,à restantes R${dinheiro - saldo} na sua conta");
            }
            Console.ReadKey(); 
        }

        // Exercicio 05
        public static void Atividade05()
        {
            int valor1, valor2;
            Console.Write("Digite um valor para o valor1: ");
            valor1 = int.Parse(Console.ReadLine());
            Console.Write("Digite um valor para o valor2: ");
            valor2 = int.Parse(Console.ReadLine());

            if (valor1 > valor2)
            {
                Console.WriteLine($"{valor1} é maior do que {valor2}");
            }
            else if (valor2 > valor1)
            {
                Console.WriteLine($"{valor2} é maior do que {valor1}");
            }
            else
            {
                Console.WriteLine($"{valor1} e {valor2} ambos são iguais");
            }
            Console.ReadKey();
        }
        
        // Exercicio 06 
        public static void Atividade06()
        {
            int numero;
            Console.Write("Digite um número para verificar se é par ou impar: ");
            numero = int.Parse(Console.ReadLine());

            if (numero % 2 == 0)
            {
                Console.WriteLine($"O {numero} é um numero par");
            }
            else
            {
                Console.WriteLine($"O {numero} é um numero impar");
            }
            Console.ReadKey();
        }

        // Main - Principal
        static void Main(string[] args)
        {

                Atividade01();
                Atividade02();
                Atividade03(); 
                Atividade04(); 
                Atividade05(); 
                Atividade06();
        }
    }
}
