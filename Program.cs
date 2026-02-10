Musica musica1 = new Musica();
musica1.nome = "Sorte Grande";  
musica1.artista = "Ivete";
musica1.duracao = 3;
musica1.Disponivel = true;
Console.WriteLine(musica1.EstaDisponivel());

Musica musica2 = new Musica();
musica2.nome = "Aquarela";
musica2.artista = "Toquinho";
musica2.duracao = 4;
musica2.Disponivel = false;


musica1.ExibirFichaTecnica();
musica2.ExibirFichaTecnica();

