using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ZapEssencial.Mensagens
{
    public class MensagemFigurinha : Mensagem
    {
        public Figurinha Fig { get; private set; }
        public MensagemFigurinha(Usuario autor, DateTime data, Figurinha Fig)
        {
            Corpo = "";
            Remetente = autor.Apelido;
            Data = data;
            this.Fig = Fig;
        }

        public override void Exibir()
        {
            Console.WriteLine($"[{Data:dd/MM/yyyy HH:mm}] Figurinha ({Fig.Extensao}, {Fig.Dados.Length / 1024.0:F2} KB) de {Remetente}");
        }

        public override string Protocolar(string quem)
        {
            string baseProtocolo = base.Protocolar(quem);
            return $"{baseProtocolo}{Fig.Extensao}§{Fig.ConvertToBase64()}";
        }
    }

    public class Figurinha 
    {
        private const long TamanhoMaximoBytes = 500 * 1024; // 500 KB (512.000 bytes)
        public static readonly HashSet<string> ExtensoesPermitidas = new(StringComparer.OrdinalIgnoreCase)
    {
        ".gif",
        ".jpg",
        ".png"
    };

        private string _extensao = string.Empty;
        private byte[] _dados = [];

        public required string Extensao
        {
            get => _extensao;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("A extensão da figurinha é obrigatória.", nameof(Extensao));

                string normalizada = value.StartsWith('.') ? value.ToLowerInvariant() : $".{value.ToLowerInvariant()}";

                if (!ExtensoesPermitidas.Contains(normalizada))
                    throw new ArgumentException($"Extensão '{value}' não permitida. Use apenas .gif, .jpg ou .png.", nameof(Extensao));

                _extensao = normalizada;
            }
        }

        public required byte[] Dados
        {
            get => _dados;
            set
            {
                ArgumentNullException.ThrowIfNull(value);

                if (value.Length == 0)
                    throw new ArgumentException("Os dados da figurinha não podem estar vazios.", nameof(Dados));

                if (value.Length >= TamanhoMaximoBytes)
                    throw new ArgumentException($"A figurinha deve ter menos de 500 KB (atual: {value.Length / 1024.0:F2} KB).", nameof(Dados));

                _dados = value;
            }
        }

        public string ConvertToBase64()
        {
            return Convert.ToBase64String(_dados);
        }
        
    }
}
