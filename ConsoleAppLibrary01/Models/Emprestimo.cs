using System;

namespace Biblioteca.Models
{
    public class Emprestimo
    {
        private const decimal ValorMultaPorDia = 2.50m;

        public Livro LivroEmprestado { get; private set; }
        public Usuario UsuarioResponsavel { get; private set; }
        public DateTime DataEmprestimo { get; private set; }
        public DateTime DataDevolucao { get; private set; }

        public Emprestimo(Livro livro, Usuario usuario, DateTime dataEmprestimo, DateTime dataDevolucao)
        {
            if (dataDevolucao < dataEmprestimo)
                throw new ArgumentException("A data de devolução não pode ser anterior à data de empréstimo.");

            LivroEmprestado = livro;
            UsuarioResponsavel = usuario;
            DataEmprestimo = dataEmprestimo;
            DataDevolucao = dataDevolucao;
        }
        public decimal CalcularMulta()
        {
            return DateTime.Now > DataDevolucao
                ? (DateTime.Now - DataDevolucao).Days * ValorMultaPorDia
                : 0.00m;
        }
    }
}