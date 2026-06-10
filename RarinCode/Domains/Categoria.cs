using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RarinCode.Domains;

[Index("Nome", Name = "UQ__Categori__7D8FE3B2ABEE763B", IsUnique = true)]
public partial class Categoria
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Nome { get; set; } = null!;

    [ForeignKey("CategoriaId")]
    [InverseProperty("Categoria")]
    public virtual ICollection<Roupa> Roupas { get; set; } = new List<Roupa>();
}
