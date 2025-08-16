using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Data.Context;
using RepositoryLayer.Data.Seeding;
using System.Runtime.CompilerServices;

namespace Full_E_Commerce_Project
{
	/*
		Local variables بيعيشوا مؤقت لحد نهاية الميثود.

		Instance fields بيعيشوا طول ما الـ Object نفسه لسه موجود.

		Static fields هما اللي بيعيشوا طول عمر التطبيق.
	 //يعني لو المتغير اللي محفوظ فيه القيمة استاتيك هيبقي القيمة هتفضل جواه طول عمر التطبيق 
	 */
	public static class MyApp
	{
		public static async Task<IApplicationBuilder> MyOwnApp(this WebApplication app)
		{
			
			// عاوز يعمل ابديت لل داتا بيز تلقائي 
			using var scope=app.Services.CreateScope();
			var dbContext=scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			////add Seeding
			await AddSeeding.Seeding(dbContext);
			await dbContext.Database.MigrateAsync();
			return app;
		}
	}
}
