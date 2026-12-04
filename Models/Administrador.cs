using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Administrador
{
    public int IdAdministrador { get; set; }

    public virtual Usuario IdAdministradorNavigation { get; set; } = null!;
}
