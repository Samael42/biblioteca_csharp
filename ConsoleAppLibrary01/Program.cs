using Biblioteca.Models;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Livro> livros = new List<Livro>();
        List<Usuario> usuarios = new List<Usuario>();
        List<Emprestimo> emprestimos = new List<Emprestimo>();

        int opcao = 0;

        while (opcao != 6)
        {
            Console.WriteLine("\n=== SISTEMA DE BIBLIOTECA ===");
            Console.WriteLine("1. Cadastrar Livro");
            Console.WriteLine("2. Cadastrar Usuário");
            Console.WriteLine("3. Realizar Empréstimo (com datas personalizadas)");
            Console.WriteLine("4. Listar Livros e Usuários");
            Console.WriteLine("5. Consultar Empréstimos e Multas");
            Console.WriteLine("6. Sair");
            Console.Write("Escolha uma opção: ");

            if (int.TryParse(Console.ReadLine(), out opcao))
            {
                switch (opcao)
                {
                    case 1:

                           Livro.Cadastrar(livros);// isso se mantem(chama o método)
                        break;

                    case 2:
                        Console.Write("Digite o nome do usuário: ");
                        string nome = Console.ReadLine();

                        try
                        {
                            Usuario novousuario = Usuario.Registrar(usuarios, nome); 
                            Console.WriteLine($"Usuário cadastrado com sucesso!");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Erro ao cadastrar usuário: {ex.Message}");
                        }
                        break;

                    case 3:
                        if (livros.Count == 0 || usuarios.Count == 0)
                        {
                            Console.WriteLine("Erro: É necessário ter pelo menos um livro e um usuário cadastrados.");
                            break;
                        }

                        Console.WriteLine("\n--- SELECIONE O USUÁRIO ---");
                        foreach (var u in usuarios)
                        {
                            Console.WriteLine($"ID: {u.Id} | Nome: {u.Nome}");
                        }
                        Console.Write("Digite o ID do usuário responsável: ");
                        if (int.TryParse(Console.ReadLine(), out int idEscolhidoUsuario))
                        {
                            Usuario usuarioEncontrado = usuarios.Find(u => u.Id == idEscolhidoUsuario);
                            if (usuarioEncontrado == null)
                            {
                                Console.WriteLine("Usuário não encontrado!");
                                break;
                            }

                            Console.WriteLine("\n--- LIVROS DISPONÍVEIS ---");
                            foreach (var l in livros)
                            {
                                if (l.Disponivel)
                                {
                                    Console.WriteLine($"ID: {l.Id} | Título: {l.Titulo} - Autor: {l.Autor}");
                                }
                            }

                            Console.Write("Digite o ID do livro que deseja emprestar: ");
                            if (int.TryParse(Console.ReadLine(), out int idEscolhidoLivro))
                            {
                                Livro livroEncontrado = livros.Find(l => l.Id == idEscolhidoLivro);
                                if (livroEncontrado == null)
                                {
                                    Console.WriteLine("Livro não encontrado!");
                                    break;
                                }

                                Console.Write("Digite a data do empréstimo (dd/MM/yyyy): ");
                                if (DateTime.TryParse(Console.ReadLine(), out DateTime dataEmp))
                                {
                                    Console.Write("Digite a data prevista de devolução (dd/MM/yyyy): ");
                                    if (DateTime.TryParse(Console.ReadLine(), out DateTime dataDev))
                                    {
                                        try
                                        {
                                            // O próprio Livro recusa se já estiver emprestado -
                                            // ninguém de fora precisa checar Disponivel antes.
                                            livroEncontrado.Emprestar();
                                            Emprestimo novoEmprestimo = new Emprestimo(livroEncontrado, usuarioEncontrado, dataEmp, dataDev);
                                            emprestimos.Add(novoEmprestimo);
                                            Console.WriteLine("Empréstimo realizado com sucesso!");
                                        }
                                        catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException)
                                        {
                                            Console.WriteLine($"Erro ao realizar empréstimo: {ex.Message}");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Data de devolução inválida.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Data de empréstimo inválida.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("ID de livro inválido.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("ID de usuário inválido.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("\n--- LISTA DE LIVROS ---");
                        if (livros.Count == 0)
                        {
                            Console.WriteLine("Nenhum livro cadastrado.");
                        }
                        else
                        {
                            foreach (var l in livros)
                            {
                                string status = l.Disponivel ? "Disponível" : "Emprestado";
                                Console.WriteLine($"ID: {l.Id} | Título: {l.Titulo} | Autor: {l.Autor} | Status: {status}");
                            }
                        }

                        Console.WriteLine("\n--- LISTA DE USUÁRIOS ---");
                        if (usuarios.Count == 0)
                        {
                            Console.WriteLine("Nenhum usuário cadastrado.");
                        }
                        else
                        {
                            foreach (var u in usuarios)
                            {
                                Console.WriteLine($"ID: {u.Id} | Nome: {u.Nome}");
                            }
                        }
                        break;

                    case 5:
                        Console.WriteLine("\n--- EMPRÉSTIMOS E MULTAS ---");
                        if (emprestimos.Count == 0)
                        {
                            Console.WriteLine("Nenhum empréstimo registrado.");
                        }
                        else
                        {
                            foreach (var e in emprestimos)
                            {
                                decimal multa = e.CalcularMulta();
                                string textoMulta = multa > 0 ? $"Multa a pagar: {multa:C2}" : "Sem multa (No prazo)";

                                Console.WriteLine($"Livro: [ID {e.LivroEmprestado.Id}] {e.LivroEmprestado.Titulo} | " +
                                                  $"Responsável: {e.UsuarioResponsavel.Nome} (ID: {e.UsuarioResponsavel.Id}) | " +
                                                  $"Retirada: {e.DataEmprestimo:dd/MM/yyyy} | " +
                                                  $"Devolução: {e.DataDevolucao:dd/MM/yyyy} | " +
                                                  $"{textoMulta}");
                            }
                        }
                        break;

                    case 6:
                        Console.WriteLine("Encerrando o sistema...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida! Tente novamente.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Por favor, digite um número válido.");
            }
        }
    }
}