using System;

namespace Biblioteca.Models
{
    public class Usuario
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }

        public Usuario(int id, string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome não pode ser vazio.");

            Id = id;
            Nome = nome;
        }

        public static Usuario Registrar(List<Usuario> usuarios, string nome)
        {
            int novoId = usuarios.Count + 1;
            Usuario novousuario = new Usuario(novoId, nome);
            usuarios.Add(novousuario);
            return novousuario;
        }
    }    
}