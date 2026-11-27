using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Entities;

public class Membership
{
    [Key]
    public int Id { get; protected set; }

    public int ClientId { get; protected set; }
    public int MembershipTypeId { get; protected set; }
    public DateTime PurchaseDate { get; protected set; }

    protected Membership() { }

    public static Membership CreateOperation(int id, int clientId, int membershipTypeId, DateTime purchaseDate)
    {
        return new Membership
        {
            Id = id,
            ClientId = clientId,
            MembershipTypeId = membershipTypeId,
            PurchaseDate = purchaseDate
        };
    }
}