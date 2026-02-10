class Musica
{
    public string Nome { get; set; }
    public string Artista { get; set; }
    public int Duracao { get; set; }
    public bool Disponivel { get; set; }

    public void ExibirFichaTecnica()
    {
        Console.WriteLine($"Música: {nome}");
        Console.WriteLine($"Artista: {artista}");
        Console.WriteLine($"Duração: {duracao} minutos");
        Console.WriteLine($"Disponível: {(disponivel ? "Disponível no plano." : "disponível no plano Plus*.")}");
    }
    
    
}





