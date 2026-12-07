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

        public MensagemFigurinha AnalisarFigurinha(string linha)
        {
            linha = (linha ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(linha))
                throw new ProtocoloInvalidoException(linha, true);
            if (!Regex.IsMatch(linha, PADROES.FIGU))
                throw new ProtocoloInvalidoException("Figurinha inválida", false);

            // 0 FIGU | 1 remetente | 2 destino | 3 data | 4 extensão | 5 base64
            string[] coisos = linha.Split(new[] { SIMBOLO }, 6);
            if (coisos.Length < 6)
                throw new ProtocoloInvalidoException("Figurinha incompleta", false);

            try
            {
                var fig = new Figurinha
                {
                    Extensao = coisos[4],
                    Dados = Convert.FromBase64String(coisos[5])
                };
                return new MensagemFigurinha(new Usuario(coisos[1]), DateTime.Parse(coisos[3]), fig);
            }
            catch
            {
                throw new ProtocoloInvalidoException("Figurinha corrompida", false);
            }
        }
    }
}
