using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public string NomeMusica { get; set; } = null!;

    public string? Descricao { get; set; }

    public int? DuracaoSegundos { get; set; }

    public DateOnly? DataLancamento { get; set; }

    public int IdArtista { get; set; }

    public int? IdAlbum { get; set; }

    public virtual ICollection<Avaliacao> Avaliacao { get; set; } = new List<Avaliacao>();

    public virtual ICollection<Favorito> Favorito { get; set; } = new List<Favorito>();

    public virtual Album? IdAlbumNavigation { get; set; }

    public virtual Artista IdArtistaNavigation { get; set; } = null!;

    public virtual ICollection<PlaylistMusica> PlaylistMusica { get; set; } = new List<PlaylistMusica>();

    public virtual ICollection<Reproducao> Reproducao { get; set; } = new List<Reproducao>();

    public virtual ICollection<Categoria> IdCategoria { get; set; } = new List<Categoria>();
}
