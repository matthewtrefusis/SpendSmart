using Microsoft.EntityFrameworkCore;
using SpendSmart.Models;
using SpendSmart.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
var databasePath = Path.Combine(builder.Environment.ContentRootPath, "spendsmart.db");
var connectionString = builder.Configuration.GetConnectionString("SpendSmart")
    ?? $"Data Source={databasePath}";
builder.Services.AddDbContext<SpendSmartDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddScoped<RecurringTransactionProcessor>();
builder.Services.AddHostedService<RecurringTransactionService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SpendSmartDbContext>();
    dbContext.Database.EnsureCreated();

    if (!dbContext.Categories.Any())
    {
        dbContext.Categories.AddRange(
            new Category { Name = "Salary", Type = TransactionType.Income },
            new Category { Name = "Freelance", Type = TransactionType.Income },
            new Category { Name = "Investment", Type = TransactionType.Income },
            new Category { Name = "Other income", Type = TransactionType.Income },
            new Category { Name = "Housing", Type = TransactionType.Expense },
            new Category { Name = "Groceries", Type = TransactionType.Expense },
            new Category { Name = "Transport", Type = TransactionType.Expense },
            new Category { Name = "Utilities", Type = TransactionType.Expense },
            new Category { Name = "Health", Type = TransactionType.Expense },
            new Category { Name = "Dining", Type = TransactionType.Expense },
            new Category { Name = "Entertainment", Type = TransactionType.Expense },
            new Category { Name = "Shopping", Type = TransactionType.Expense },
            new Category { Name = "Subscriptions", Type = TransactionType.Expense },
            new Category { Name = "Other expense", Type = TransactionType.Expense });
        dbContext.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
