using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ZapEssencial.Protocolo
{
    public class ProtocoloInvalidoException : Exception
    {
        public bool vazio;
        public ProtocoloInvalidoException(string mensagem, bool v) : base(mensagem)
        {
            vazio = v;
        }
    }

    public class ServidorOfflineException : Exception
    {
        public ServidorOfflineException(string mensagem) : base(mensagem)
        {
        }
    }

    public class CanalOcupadoException : Exception {
        public CanalOcupadoException(string mensagem) : base(mensagem)
        { }
    }
    public class UsuarioEmUsoException : Exception { }
}
