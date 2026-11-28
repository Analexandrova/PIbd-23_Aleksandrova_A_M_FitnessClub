using FitnessClub.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Entities;

public class FitnessClass
{
    [Key]
    public int Id { get; protected set; }

    public int TrainerId { get; protected set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; protected set; } = string.Empty;

    public WeekDays ScheduleDays { get; protected set; }
    public int MaxPlaces { get; protected set; }

    protected FitnessClass() { }

    public static FitnessClass CreateOperation(int id, int trainerId, string name, WeekDays scheduleDays, int maxPlaces)
    {
        return new FitnessClass
        {
            Id = id,
            TrainerId = trainerId,
            Name = name ?? string.Empty,
            ScheduleDays = scheduleDays,
            MaxPlaces = maxPlaces
        };
    }
}