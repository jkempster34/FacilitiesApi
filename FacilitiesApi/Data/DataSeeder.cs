using FacilitiesApi.Models;

namespace FacilitiesApi.Data;

public static class DataSeeder
{
    // Static is like a class method, there is no instance
    public static void Seed(AppDbContext db)
    {
        if (db.Lenders.Any())
        {
            return;
        }
        
        var lenderA = new Lender { Name = "Lender A" };
        var lenderB = new Lender { Name = "Lender B" };

        db.Lenders.AddRange(lenderA, lenderB);

        db.Facilities.AddRange(
            new Facility { Amount = 100000, Lender = lenderA },
            new Facility { Amount = 200000, Lender = lenderA },
            new Facility { Amount = 150000, Lender = lenderB }
        );

        db.SaveChanges();
    }
}