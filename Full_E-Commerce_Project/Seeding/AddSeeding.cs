using CoreLayer.Models;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RepositoryLayer.Data.Seeding
{
	public static class AddSeeding
	{
		// اول حاجة هعمل سييد لل كاتيجوريز ثم البرودكتس ثم الفوتوس
		// هجيب موقعهم الاول وبعدين هقراهم 
		public static async Task Seeding(ApplicationDbContext dbContext) 
		{
			//var mustSave = false;
			//get Path
			var categoriesPath = Path.Combine(Directory.GetCurrentDirectory(), "Seeding", "categories.json");
			//Read File
			var categoriesJson=File.ReadAllText(categoriesPath);
			//set as Categories
			var categories =JsonSerializer.Deserialize<List<Category>>(categoriesJson);
			//add to Db If column in DB has NO Data
			if(!dbContext.Categories.Any()&& categories!=null&&categories.Any())
			{
				await dbContext.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Categories', RESEED, 0);"); // علشان يصفر ال id لو الجدول فاضي يبدأ من 1 يعني 
				await dbContext.Categories.AddRangeAsync(categories);
				await dbContext.SaveChangesAsync();
			}
			//Continue
			//get Path
			var productsPath = Path.Combine(Directory.GetCurrentDirectory(), "Seeding", "products.json");
			//Read File
			var productsJson = File.ReadAllText(productsPath);
			//set as products
			var products = JsonSerializer.Deserialize<List<Product>>(productsJson);
			//add to Db If column in DB has NO Data
			if (!dbContext.Products.Any() && products != null && products.Any())
			{
				await dbContext.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Products', RESEED, 0);");
				await dbContext.Products.AddRangeAsync(products);
				await dbContext.SaveChangesAsync();
			}
			//Continue
			//get Path
			var photosPath = Path.Combine(Directory.GetCurrentDirectory(), "Seeding", "photos.json");
			//Read File
			var photosJson = File.ReadAllText(photosPath);
			//set as products
			var photos = JsonSerializer.Deserialize<List<Photo>>(photosJson);
			//add to Db If column in DB has NO Data
			if (!dbContext.Photos.Any() && photos != null && photos.Any())
			{
				await dbContext.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Photos', RESEED, 0);");
				await dbContext.Photos.AddRangeAsync(photos);
				await dbContext.SaveChangesAsync();
			}

			//Final.. Yo Must Save Changes.. // مينفعش اعمل كده .. لازم احفظ الاول ال كاتيجوري لان ال برودكتس مرتبط بيها وبعدها احفظ ال برودكتس لان ال فوتوس مرتبطه بيها ف مينفعش احفظ كله مرة واحده 
			//if (mustSave)
			//{
			//await dbContext.SaveChangesAsync();
			//}
		}
	}
}
