using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using MyBlazorHybridApp.Shared.Data;
using MyBlazorHybridApp.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlazorHybridApp.Shared.Controllers
{

    public class SpecialsController
    {
        private readonly PizzaStoreContext _db;

        public SpecialsController(PizzaStoreContext db)
        {
            _db = db;
        }

        public async Task<List<PizzaSpecial>> GetSpecialsAsync()
        {
            return await _db.Specials
                            .OrderByDescending(s => s.BasePrice)
                            .ToListAsync();
        }
    }
}
