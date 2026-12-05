using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZapEssencial.Mensagens
{
    public class MensagemSistema : Mensagem
    {
        public int Prioridade;
        public override void Exibir()
        {
            Console.WriteLine("[SISTEMA] : " + Corpo);
        }
    }
}
