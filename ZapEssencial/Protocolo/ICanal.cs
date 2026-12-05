using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZapEssencial.Protocolo
{
    public interface ICanal
    {
        string LerCanalCliente();
        void EscreverCanalCliente(string text);
        string LerCanalServidor();
        void EscreverCanalServidor(string text);
    }
}
