using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Entities;

public class Client
{
    [Key]
    public int Id { get; protected set; }

    [Required]
    [MaxLength(200)]
    public string FullName { get; protected set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Phone { get; protected set; } = string.Empty;

    protected Client() { }

    public static Client CreateEntity(int id, string fullName, string phone)
    {
        return new Client
        {
            Id = id,
            FullName = fullName ?? string.Empty,
            Phone = phone ?? string.Empty
        };
    }
}