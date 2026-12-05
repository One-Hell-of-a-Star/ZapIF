using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZapEssencial
{
    public class Usuario
    {
        public string Apelido { get; private set; }
        List<Usuario> contatos;


        public Usuario(string nome)
        {
            Apelido = nome;
        }

        public override bool Equals(object obj)
        {
            if (obj is Usuario outro)
                return this.Apelido == outro.Apelido;
            return false;
        }

        public override int GetHashCode()
        {
            return Apelido.GetHashCode();
        }
    }
}
