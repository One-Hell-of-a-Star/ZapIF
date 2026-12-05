using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ZapEssencial.Mensagens;

namespace ZapEssencial.Protocolo
{
    public class AnalistaProtocolo
    {
        public static class PADROES
        {
            public const string ENVIAR = @"^ENVIAR\§[^§]+\§[^§]+\§\d\d\d\d-\d\d-\d\dT\d\d:\d\d\§.*$";
            public const string LISTAR = @"^LISTAR\§";
            public const string LOGIN = @"^LOGIN\§[^§]+\§[^§]+\§\d\d\d\d-\d\d-\d\dT\d\d:\d\d\§.*$";
            public const string SAIR = @"^SAIR\§";
            public const string FIGU = @"^FIGU\§[^§]+\§[^§]+\§\d\d\d\d-\d\d-\d\dT\d\d:\d\d\§.*$";
        }

        private const char SIMBOLO = '§';
        public MensagemTexto Analisar(string linha)
        {
            linha = (linha ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(linha))
            {
                throw new ProtocoloInvalidoException(linha, true);
            }
            if (!Regex.IsMatch(linha, PADROES.ENVIAR))
            {
                throw new ProtocoloInvalidoException(linha, false);
            }
            string[] coisos = linha.Split(new[] { SIMBOLO }, 5);

            if (coisos[4].Length > 250)
            {
                throw new ProtocoloInvalidoException("Mensagem grande demais", false);
            }

            MensagemTexto a;
            try
            {
                a = new MensagemTexto(coisos[4].Replace("|", "\r\n"), new Usuario(coisos[1]), DateTime.Parse(coisos[3]));
            }
            catch
            {
                throw new ProtocoloInvalidoException("Data incompativel", false);
            }
            return a;
        }

        public string[] AnalisarLinha(string linha)
        {
            linha = (linha ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(linha))
            {
                throw new ProtocoloInvalidoException(linha, true);
            }

            return linha.Split(new[] { SIMBOLO }, 5);

        }
    }
}
