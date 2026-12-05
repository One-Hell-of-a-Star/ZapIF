using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ZapEssencial.Mensagens
{
    public class MensagemTexto : Mensagem
    {
        public override void Exibir()
        {
            Console.WriteLine("Mensagem de " + Remetente + " : " + Corpo);
        }

        public MensagemTexto(string texto, Usuario autor, DateTime data)
        {
            Remetente = autor.Apelido;
            Corpo = texto;
            Data = data;
        }
    }
}
