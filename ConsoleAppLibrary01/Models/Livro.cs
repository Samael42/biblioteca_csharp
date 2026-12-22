using System;
using System.Collections.Generic;

namespace Biblioteca.Models
{
    public class Livro
    {
        public int Id { get; private set; }
        public string Titulo { get; private set; }
        public string Autor { get; private set; }
        public bool Disponivel { get; private set; }

        public Livro(int id, string titulo, string autor)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("O título não pode ser vazio.");
            if (string.IsNullOrWhiteSpace(autor))
                throw new ArgumentException("O autor não pode ser vazio.");

            Id = id;
            Titulo = titulo;
            Autor = autor;
            Disponivel = true;


        }

        // O próprio livro decide se pode ser emprestado.
        // Quem chama não precisa (e não deveria) checar Disponivel antes.
        // "static" quer dizer que esse método pertence à classe Livro em si,
        // não a um livro específico já existente faz sentido, porque quando
        // cadastramos, ainda não existe nenhum livro para chamar o método nele.

        public static Livro Cadastrar(List<Livro> livros)// Aqui ou eu deixava um retorno null no catch ou deixava o método como public static void
        {
            Console.WriteLine("Digite o título do Livro:");
            string titulo = Console.ReadLine();
            Console.WriteLine("Digite o autor do Livro:");
            string autor = Console.ReadLine();

            try
            {
                Livro novolivro = new Livro(livros.Count + 1, titulo, autor);
                livros.Add(novolivro);
                return novolivro;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Erro ao cadastrar o livro: {ex.Message}");
                return null;
            }
        }

        public void Emprestar()
        {
            if (!Disponivel)
                throw new InvalidOperationException($"O livro '{Titulo}' já está emprestado.");

            Disponivel = false;
        }

        public void Devolver()
        {
            Disponivel = true;
        }
    }
}