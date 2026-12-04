using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Estatistica
{
    public int IdEstatistica { get; set; }

    public int IdUsuario { get; set; }

    public int TotalReproducoes { get; set; }

    public int TotalAvaliacoes { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
