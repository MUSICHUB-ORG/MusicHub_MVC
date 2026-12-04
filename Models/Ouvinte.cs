using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Ouvinte
{
    public int IdOuvinte { get; set; }

    public virtual ICollection<Amizade> AmizadeIdAmigoNavigation { get; set; } = new List<Amizade>();

    public virtual ICollection<Amizade> AmizadeIdOuvinteNavigation { get; set; } = new List<Amizade>();

    public virtual ICollection<Avaliacao> Avaliacao { get; set; } = new List<Avaliacao>();

    public virtual ICollection<Favorito> Favorito { get; set; } = new List<Favorito>();

    public virtual Usuario IdOuvinteNavigation { get; set; } = null!;

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();

    public virtual ICollection<Reproducao> Reproducao { get; set; } = new List<Reproducao>();

    public virtual ICollection<SegueArtista> SegueArtista { get; set; } = new List<SegueArtista>();
}
