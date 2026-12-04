using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Categoria
{
    public int IdCategoria { get; set; }

    public string NomeCategoria { get; set; } = null!;

    public string? CaminhoImagem { get; set; }

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();
}
