using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class SegueArtista
{
    public int IdOuvinte { get; set; }

    public int IdArtista { get; set; }

    public DateTime DataSeguida { get; set; }

    public virtual Artista IdArtistaNavigation { get; set; } = null!;

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;
}
