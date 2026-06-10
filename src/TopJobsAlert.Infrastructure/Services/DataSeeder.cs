using Microsoft.EntityFrameworkCore;
using TopJobsAlert.Domain.Entities;
using TopJobsAlert.Infrastructure.Data;

namespace TopJobsAlert.Infrastructure.Services;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Categories.AnyAsync()) return;

        var categories = new List<Category>
        {
            new() { Name = "IT-Sware/DB/QA/Web/Graphics/GIS", Slug = "SDQ", DisplayOrder = 1 },
            new() { Name = "IT-HWare/Networks/Systems", Slug = "HNS", DisplayOrder = 2 },
            new() { Name = "Accounting/Auditing/Finance", Slug = "ACA", DisplayOrder = 3 },
            new() { Name = "Banking & Finance/Insurance", Slug = "BAF", DisplayOrder = 4 },
            new() { Name = "Sales/Marketing/Merchandising", Slug = "SMM", DisplayOrder = 5 },
            new() { Name = "HR/Training", Slug = "HAT", DisplayOrder = 6 },
            new() { Name = "Corporate Management/Analysts", Slug = "COM", DisplayOrder = 7 },
            new() { Name = "Office Admin/Secretary/Receptionist", Slug = "OAS", DisplayOrder = 8 },
            new() { Name = "Civil Eng/Interior Design/Architecture", Slug = "CCE", DisplayOrder = 9 },
            new() { Name = "IT-Telecoms", Slug = "ITT", DisplayOrder = 10 },
            new() { Name = "Customer Relations/Public Relations", Slug = "CUR", DisplayOrder = 11 },
            new() { Name = "Logistics/Warehouse/Transport", Slug = "LWT", DisplayOrder = 12 },
            new() { Name = "Eng-Mech/Auto/Elec", Slug = "MAE", DisplayOrder = 13 },
            new() { Name = "Manufacturing/Operations", Slug = "POS", DisplayOrder = 14 },
            new() { Name = "Media/Advert/Communication", Slug = "MAC", DisplayOrder = 15 },
            new() { Name = "Hotel/Restaurant/Hospitality", Slug = "HRF", DisplayOrder = 16 },
            new() { Name = "Travel/Tourism", Slug = "HOT", DisplayOrder = 17 },
            new() { Name = "Sports/Fitness/Recreation", Slug = "SRF", DisplayOrder = 18 },
            new() { Name = "Medical/Nursing/Healthcare", Slug = "MHN", DisplayOrder = 19 },
            new() { Name = "Legal/Law", Slug = "LEL", DisplayOrder = 20 },
            new() { Name = "Supervision/Quality Control", Slug = "SQC", DisplayOrder = 21 },
            new() { Name = "Apparel/Clothing", Slug = "APC", DisplayOrder = 22 },
            new() { Name = "Ticketing/Airline/Marine", Slug = "AIM", DisplayOrder = 23 },
            new() { Name = "Education", Slug = "TAL", DisplayOrder = 24 },
            new() { Name = "R&D/Science/Research", Slug = "RLT", DisplayOrder = 25 },
            new() { Name = "Agriculture/Dairy/Environment", Slug = "AGD", DisplayOrder = 26 },
            new() { Name = "Security", Slug = "SEC", DisplayOrder = 27 },
            new() { Name = "Fashion/Design/Beauty", Slug = "BEC", DisplayOrder = 28 },
            new() { Name = "International Development", Slug = "IDV", DisplayOrder = 29 },
            new() { Name = "KPO/BPO", Slug = "KPO", DisplayOrder = 30 },
            new() { Name = "Imports/Exports", Slug = "IME", DisplayOrder = 31 },
        };

        var filters = new List<Filter>
        {
            new() { Name = "All", Slug = "all" },
            new() { Name = "Government Jobs", Slug = "government" },
            new() { Name = "NGO/INGO", Slug = "ngo" },
            new() { Name = "Private Sector", Slug = "private" },
            new() { Name = "Semi-Government", Slug = "semi-government" },
            new() { Name = "Foreign Jobs", Slug = "foreign" },
        };

        context.Categories.AddRange(categories);
        context.Filters.AddRange(filters);
        await context.SaveChangesAsync();
    }
}
