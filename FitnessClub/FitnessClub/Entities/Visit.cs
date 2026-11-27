using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Entities;

public class Visit
{
    [Key]
    public int Id { get; protected set; }

    public int ClientId { get; protected set; }
    public int ClassId { get; protected set; }
    public DateTime VisitDate { get; protected set; }

    protected Visit() { }

    public static Visit CreateOperation(int id, int clientId, int classId, DateTime visitDate)
    {
        return new Visit
        {
            Id = id,
            ClientId = clientId,
            ClassId = classId,
            VisitDate = visitDate
        };
    }
}