using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Amizade
{
    public int IdOuvinte { get; set; }

    public int IdAmigo { get; set; }

    public DateTime DataAmizade { get; set; }

    public virtual Ouvinte IdAmigoNavigation { get; set; } = null!;

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;
}
