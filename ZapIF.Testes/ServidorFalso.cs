using System.Collections.Concurrent;
using System.Text;

namespace ZapEssencial.Testes;

/// <summary>
/// Simula o servidor: lê (e esvazia) o {apelido}.serv, registra o que o cliente
/// escreveu e, se quiser, responde escrevendo no {apelido}.cli.
/// </summary>
public sealed class ServidorFalso : IDisposable
{
    private readonly string _arquivoServ;
    private readonly string _arquivoCli;
    private readonly Func<string, string?> _resposta;
    private readonly CancellationTokenSource _cts = new();
    private readonly ConcurrentQueue<string> _recebidas = new();
    private readonly Task _laco;

    public ServidorFalso(string pastaCanal, string apelido, Func<string, string?>? resposta = null)
    {
        _arquivoServ = Path.Combine(pastaCanal, apelido + ".serv");
        _arquivoCli = Path.Combine(pastaCanal, apelido + ".cli");
        _resposta = resposta ?? RespostaPadrao;
        _laco = Task.Run(Laco);
    }

    /// <summary>Aceita o login e ignora todo o resto.</summary>
    public static string? RespostaPadrao(string linha) =>
        linha.StartsWith("LOGIN§") ? "SUCESSO§" : null;

    /// <summary>Tudo o que o cliente escreveu no canal do servidor, em ordem.</summary>
    public IReadOnlyList<string> Recebidas => _recebidas.ToArray();

    /// <summary>Escreve algo no canal do cliente (como o servidor faria).</summary>
    public void EnviarParaCliente(string texto) => Anexar(texto);

    private async Task Laco()
    {
        while (!_cts.IsCancellationRequested)
        {
            string? linha = LerELimpar();
            if (!string.IsNullOrEmpty(linha))
            {
                _recebidas.Enqueue(linha);
                string? resposta = _resposta(linha);
                if (resposta != null)
                    Anexar(resposta);
            }

            try { await Task.Delay(10, _cts.Token); }
            catch (OperationCanceledException) { break; }
        }
    }

    private string? LerELimpar()
    {
        try
        {
            // FileShare.None: se o cliente estiver escrevendo, a abertura falha e tentamos de novo
            using var fs = new FileStream(_arquivoServ, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            if (fs.Length == 0)
                return null;

            var buffer = new byte[fs.Length];
            fs.ReadExactly(buffer);
            fs.SetLength(0);
            return Encoding.UTF8.GetString(buffer);
        }
        catch (IOException) { return null; }               // inclui arquivo/pasta inexistente
        catch (UnauthorizedAccessException) { return null; }
    }

    private void Anexar(string texto)
    {
        for (int i = 0; i < 50; i++)
        {
            try
            {
                File.AppendAllText(_arquivoCli, texto);
                return;
            }
            catch (IOException)
            {
                Thread.Sleep(10); // cliente está lendo o arquivo
            }
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        try { _laco.Wait(1000); } catch (AggregateException) { }
        _cts.Dispose();
    }
}
