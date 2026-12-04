using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Favorito
{
    public int IdOuvinte { get; set; }

    public int IdMusica { get; set; }

    public DateTime DataFavorito { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;
}
