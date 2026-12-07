namespace ZapEssencial.Mensagens
{
    public abstract class Mensagem
    {
        public string Remetente { get; set; }
        public DateTime Data { get; set; }
        public string Corpo { get; set; }

        public string Destino { get; set; }

        public abstract void Exibir();

        public virtual string Protocolar(string quem)
        {
            Destino = quem;
            return Remetente + "§" + quem + "§" + Data.ToString("yyyy-MM-dd") + "T" + Data.Hour.ToString("00") + ":" + Data.Minute.ToString("00") + "§" + Corpo.Replace("\r\n", "|");
        }
    }
}
