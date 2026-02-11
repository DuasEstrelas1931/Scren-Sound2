Musica musica1 = new Musica();
musica1.Nome = "Sorte Grande";  
musica1.Artista = "Ivete";
musica1.Duracao = 3;
musica1.Disponivel = true;
musica1
Console.WriteLine(musica1.DescricaoResumida());

Musica musica2 = new Musica();
musica2.Nome = "Aquarela";
musica2.Artista = "Toquinho";
musica2.Duracao = 4;
musica2.Disponivel = false;


musica1.ExibirFichaTecnica();
musica2.ExibirFichaTecnica();

