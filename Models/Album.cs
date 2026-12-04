using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Album
{
    public int IdAlbum { get; set; }

    public string NomeAlbum { get; set; } = null!;

    public string? CapaAlbum { get; set; }

    public DateOnly? DataLancamento { get; set; }

    public int IdArtista { get; set; }

    public virtual Artista IdArtistaNavigation { get; set; } = null!;

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();
}
