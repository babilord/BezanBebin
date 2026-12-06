using Microsoft.AspNetCore.Identity;
using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Model.SqlModels;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.DAL.SqlRepositories.GlobalRepository;
using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;

namespace BezanBebinApi.Web.Data;

public static class DatabaseSeed
{
	public static IApplicationBuilder IntializeDatabase(this IApplicationBuilder app)
	{

		using var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope();
		var dbContext = scope.ServiceProvider.GetService<ApplicationDbContext>();

		var userManager = scope.ServiceProvider.GetService<UserManager<AppUser>>();
		var roleManager = scope.ServiceProvider.GetService<RoleManager<IdentityRole>>();
		var CountryManager = scope.ServiceProvider.GetService<CountryRepository>();


		//dbContext.Database.Migrate();
		//dbContext.Database.EnsureCreated();
		/*dbContext.Database.ExecuteSqlRaw("CREATE EXTENSION IF NOT EXISTS earthdistance CASCADE;");
		try
		{
			dbContext.Database.ExecuteSqlRaw("CREATE OPERATOR <@> (PROCEDURE = earth_distance,LEFTARG = earth,RIGHTARG = earth);");
		}
		catch (Exception)
		{ }*/

		if (!roleManager.RoleExistsAsync("Admin").GetAwaiter().GetResult())
		{
			var role = new IdentityRole() { Name = "Admin" };
			roleManager.CreateAsync(role).GetAwaiter().GetResult();

		}

		if (!roleManager.RoleExistsAsync("User").GetAwaiter().GetResult())
		{
			var role = new IdentityRole() { Name = "User" };
			roleManager.CreateAsync(role).GetAwaiter().GetResult();
		}
		if (!roleManager.RoleExistsAsync("Renter").GetAwaiter().GetResult())
		{
			var role = new IdentityRole() { Name = "Renter" };
			roleManager.CreateAsync(role).GetAwaiter().GetResult();
		}
		if (!roleManager.RoleExistsAsync("Owner").GetAwaiter().GetResult())
		{
			var role = new IdentityRole() { Name = "Owner" };
			roleManager.CreateAsync(role).GetAwaiter().GetResult();
		}

		//----------------- new role
		if (!roleManager.RoleExistsAsync("Customer service").GetAwaiter().GetResult())
		{
			var role = new IdentityRole() { Name = "Customer service" };
			roleManager.CreateAsync(role).GetAwaiter().GetResult();
		}
		if (!roleManager.RoleExistsAsync("Damage Waiver").GetAwaiter().GetResult())
		{
			var role = new IdentityRole() { Name = "Damage Waiver" };
			roleManager.CreateAsync(role).GetAwaiter().GetResult();
		}
		if (!roleManager.RoleExistsAsync("Bank transfers").GetAwaiter().GetResult())
		{
			var role = new IdentityRole() { Name = "Bank transfers" };
			roleManager.CreateAsync(role).GetAwaiter().GetResult();
		}

		if (!userManager.Users.Any(x => x.UserName == "Admin"))
		{
			var newUser = new AppUser()
			{
				UserName = "Admin",
				Email = "admin@yahoo.com",
				EmailConfirmed = true,
				NormalizedEmail = "admin@yahoo.com",
				IsActive = true,
				AccountType = UserTypeEnum.Admin,
				Address1 = "Rental",
				Address2 = "none",
				PhoneNumber = "000",
				CompanyName = "Rental",
				RoutingNumber = "00",
				PasswordRetryCount = 1,
				CreatedOn = DateTime.UtcNow.ToUniversalTime(),
				FirstName = "-",
				IsDeleted = false,
				LastName = "-",
				IsBankAccountLinked = false,
				ZipCode = "-",
				IsSuperSeller = true,
				CreatedBy = "system",
				ModifiedBy = "system",
			};
			var result = userManager.CreateAsync(newUser, "Admin@12").GetAwaiter().GetResult();
			userManager.AddToRoleAsync(newUser, "Admin").GetAwaiter().GetResult();
		}

/*		//CustomerService
		if (!userManager.Users.Any(x => x.UserName == "CustomerService"))
		{
			var newUser = new AppUser()
			{
				UserName = "CustomerService",
				Email = "CustomerService@yahoo.com",
				EmailConfirmed = true,
				NormalizedEmail = "CustomerService@yahoo.com",
				IsActive = true,
				AccountType = UserTypeEnum.Admin,
				Address1 = "Rental",
				Address2 = "none",
				PhoneNumber = "000",
				CompanyName = "Rental",
				RoutingNumber = "00",
				PasswordRetryCount = 1,
				CreatedOn = DateTime.UtcNow.ToUniversalTime(),
				FirstName = "-",
				IsDeleted = false,
				LastName = "-",
				IsBankAccountLinked = false,
				ZipCode = "-",
				IsSuperSeller = true,
				CreatedBy = "system",
				ModifiedBy = "system",
			};
			var result = userManager.CreateAsync(newUser, "Admin@12").GetAwaiter().GetResult();
			userManager.AddToRoleAsync(newUser, "Customer service").GetAwaiter().GetResult();
		}

		//DamageWaiver
		if (!userManager.Users.Any(x => x.UserName == "DamageWaiver"))
		{
			var newUser = new AppUser()
			{
				UserName = "DamageWaiver",
				Email = "DamageWaiver@yahoo.com",
				EmailConfirmed = true,
				NormalizedEmail = "DamageWaiver@yahoo.com",
				IsActive = true,
				AccountType = UserTypeEnum.Admin,
				Address1 = "Rental",
				Address2 = "none",
				PhoneNumber = "000",
				CompanyName = "Rental",
				RoutingNumber = "00",
				PasswordRetryCount = 1,
				CreatedOn = DateTime.UtcNow.ToUniversalTime(),
				FirstName = "-",
				IsDeleted = false,
				LastName = "-",
				IsBankAccountLinked = false,
				ZipCode = "-",
				IsSuperSeller = true,
				CreatedBy = "system",
				ModifiedBy = "system",
			};
			var result = userManager.CreateAsync(newUser, "Admin@12").GetAwaiter().GetResult();
			userManager.AddToRoleAsync(newUser, "Damage Waiver").GetAwaiter().GetResult();
		}

		//BankTransfers
		if (!userManager.Users.Any(x => x.UserName == "BankTransfers"))
		{
			var newUser = new AppUser()
			{
				UserName = "BankTransfers",
				Email = "BankTransfers@yahoo.com",
				EmailConfirmed = true,
				NormalizedEmail = "BankTransfers@yahoo.com",
				IsActive = true,
				AccountType = UserTypeEnum.Admin,
				Address1 = "Rental",
				Address2 = "none",
				PhoneNumber = "000",
				CompanyName = "Rental",
				RoutingNumber = "00",
				PasswordRetryCount = 1,
				CreatedOn = DateTime.UtcNow.ToUniversalTime(),
				FirstName = "-",
				IsDeleted = false,
				LastName = "-",
				IsBankAccountLinked = false,
				ZipCode = "-",
				IsSuperSeller = true,
				CreatedBy = "system",
				ModifiedBy = "system",
			};
			var result = userManager.CreateAsync(newUser, "Admin@12").GetAwaiter().GetResult();
			userManager.AddToRoleAsync(newUser, "Bank transfers").GetAwaiter().GetResult();
		}
*/
		if (!CountryManager.Any(x => x.Name == "United States").GetAwaiter().GetResult())
		{
			var cu = new Country
			{
				DisplayOrder = 233,
				CountryId = 233,
				Name = "United States",
				TaxFee = 0,
				IsActive = true,
				Show = true,
				PhoneCode = "1",
				Capital = "Washington",
				Currency = "USD",
				CurrencyName = "United States dollar",
				Region = "Americas",
				RegionId = 2,
				Latitude = "38",
				Longitude = "-97",
				CountryCode = null,
				StateCode = null,
				ParentId = null,
				Type = "Country",

			};
			var result = CountryManager.Create(cu).GetAwaiter().GetResult();
			if (result)
			{
				var state1 = new Country
				{
					DisplayOrder = 1462,
					CountryId = 233,
					Name = "Washington",
					TaxFee = 0,
					IsActive = true,
					Show = true,

					PhoneCode = null,
					Capital = null,
					Currency = null,
					Region = null,
					RegionId = 0,

					CountryCode = "US",
					CurrencyName = "United States",
					StateCode = "WA",
					Type = "state",
					Latitude = "47.7510741",
					Longitude = "-120.7401385",
					ParentId = cu.Id,
				};
				CountryManager.Create(state1).GetAwaiter().GetResult();

				var state2 = new Country
				{
					DisplayOrder = 1452,
					CountryId = 233,
					Name = "New York",
					TaxFee = 0,
					IsActive = true,
					Show = true,

					PhoneCode = null,
					Capital = null,
					Currency = null,
					Region = null,
					RegionId = 0,

					CountryCode = "US",
					CurrencyName = "United States",
					StateCode = "NY",
					Type = "state",
					Latitude = "40.7127753",
					Longitude = "-74.0059728",
					ParentId = cu.Id,
				};
				CountryManager.Create(state2).GetAwaiter().GetResult();
			}
		}

        if (!CountryManager.Any(x => x.Name == "Iran").GetAwaiter().GetResult())
        {
            var cu = new Country
            {
                DisplayOrder = 0,
                CountryId = 1,
                Name = "Iran",
                TaxFee = 0,
                IsActive = true,
                Show = true,
                PhoneCode = "98",
                Capital = "Iran",
                Currency = "IRR",
                CurrencyName = "Rial",
                Region = "Asia",
                RegionId = 1,
                Latitude = "",
                Longitude = "",
                CountryCode = null,
                StateCode = null,
                ParentId = null,
                Type = "Country",
				IsAvailable = true

            };
            var result = CountryManager.Create(cu).GetAwaiter().GetResult();
        }
        dbContext.SaveChanges();
		return app;
	}
}