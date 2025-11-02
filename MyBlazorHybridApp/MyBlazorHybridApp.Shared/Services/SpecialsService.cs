// MyBlazorHybridApp.Shared/Services/SpecialsService.cs
using MyBlazorHybridApp.Shared.Models;
using MyBlazorHybridApp.Shared.Data;
using Microsoft.EntityFrameworkCore;

public class SpecialsService
{
    private readonly PizzaStoreContext _db;

    public SpecialsService(PizzaStoreContext db)
    {
        _db = db;
    }

    public async Task<List<PizzaSpecial>> GetSpecialsAsync()
    {
        return _db.Specials
                         .AsEnumerable()
                         .OrderByDescending(s => s.BasePrice)
                         .ToList(); // <--- Changed ToListAsync() to ToList()
    }
}