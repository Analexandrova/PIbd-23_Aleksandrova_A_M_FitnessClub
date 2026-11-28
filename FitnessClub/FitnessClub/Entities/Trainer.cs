using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Entities;

public class Trainer
{
    [Key]
    public int Id { get; protected set; }

    [Required]
    [MaxLength(200)]
    public string FullName { get; protected set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Specialization { get; protected set; } = string.Empty;

    protected Trainer() { }

    public static Trainer CreateEntity(int id, string fullName, string specialization)
    {
        return new Trainer
        {
            Id = id,
            FullName = fullName ?? string.Empty,
            Specialization = specialization ?? string.Empty
        };
    }
}