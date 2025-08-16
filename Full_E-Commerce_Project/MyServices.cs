using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Data.Context;
using RepositoryLayer.unitOfWork;

namespace Full_E_Commerce_Project
{
	public static class MyServices
	{
		public static IServiceCollection OwnServices(this IServiceCollection services,IConfiguration config)
		{
			services.AddDbContext<ApplicationDbContext>(
				opt => opt.UseSqlServer(config.GetConnectionString("DefaultConnection"))
				);
			services.AddScoped<IUnitOfWork,UnitOfWork>();
			return services;
		}
	}
}
