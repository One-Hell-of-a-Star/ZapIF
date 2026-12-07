using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZapEssencial.Mensagens
{
    public interface IRepositorioMensagens
    {
        void Guardar(Mensagem m, string destino);
        List<Mensagem> Listar(string quem);
    }
}
