using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Reproducao
{
    public int IdReproducao { get; set; }

    public int IdOuvinte { get; set; }

    public int IdMusica { get; set; }

    public DateTime DataReproducao { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;
}
