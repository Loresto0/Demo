using System;
using System.Collections.Generic;

namespace AvaloniaApplication1.Models;

public partial class User
{
    public int Iduser { get; set; }

    public string Nameuser { get; set; } = null!;

    public int Idrole { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual Role IdroleNavigation { get; set; } = null!;
}
