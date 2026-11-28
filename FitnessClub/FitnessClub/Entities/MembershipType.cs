using FitnessClub.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Entities;

public class MembershipType
{
    [Key]
    public int Id { get; protected set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; protected set; } = string.Empty;

    public decimal Price { get; protected set; }
    public int DurationDays { get; protected set; }
    public MembershipCategory Category { get; protected set; }

    protected MembershipType() { }

    public static MembershipType CreateEntity(int id, string name, decimal price, int durationDays, MembershipCategory category)
    {
        return new MembershipType
        {
            Id = id,
            Name = name ?? string.Empty,
            Price = price,
            DurationDays = durationDays,
            Category = category
        };
    }
}