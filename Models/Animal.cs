using System;
using System.Collections.Generic;

namespace petmatch_mvc.Models;

public partial class Animal
{
    public int IdAnimal { get; set; }

    public string Nome { get; set; } = null!;

    public string Especie { get; set; } = null!;

    public int Idade { get; set; }

    public string? Raca { get; set; }

    public string Cidade { get; set; } = null!;

    public string? ImagemUrl { get; set; }

    public bool Disponivel { get; set; }
}
