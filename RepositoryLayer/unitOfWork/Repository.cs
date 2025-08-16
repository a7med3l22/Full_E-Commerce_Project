using CoreLayer.Models;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.unitOfWork
{
	public class Repository<T>:IGenericRepo<T> where T : BaseClass<int>
	{
		private readonly ApplicationDbContext dbContext;

		public Repository(ApplicationDbContext dbContext )
		{
			this.dbContext = dbContext;
		}
		//GetAll
		public async Task<IReadOnlyList<T>> GetAllAsync()
		{
			return await dbContext.Set<T>().AsNoTracking().ToListAsync();
		}
		//GetAllSpec
		public async Task<IReadOnlyList<T>> GetAllSpecAsync(params Expression<Func<T, object>>[] funcsSpec) 
		{
			//include(x=>x.photo);
			IQueryable<T> query = dbContext.Set<T>().AsNoTracking();

			query=funcsSpec.Aggregate(query, (x, y) => x.Include(y));
			//foreach (var func in funcsSpec) {
			//	query = query.Include(func);
			//}
			return await query.ToListAsync();
		}
		//GetById
		public async Task<T?> GetByIdAsync(int Id)
		{
			IQueryable<T> query = dbContext.Set<T>().AsNoTracking();
			return await query.FirstOrDefaultAsync(p => p.Id == Id);
		}
		//GetByIdSpec
		public async Task<T?> GetByIdSpecAsync(int Id,params Expression<Func<T,object>>[] funcs)
		{
			IQueryable<T> query = dbContext.Set<T>().AsNoTracking();
			query=funcs.Aggregate(query, (value, func) => value.Include(func));
			return await query.FirstOrDefaultAsync(p=>p.Id== Id);
		}
		//Add
		public async Task AddAsync(T entity)
		{
			await dbContext.Set<T>().AddAsync(entity);
		}
		//Remove
		public void Remove(int id)
		{
			var entity = Activator.CreateInstance<T>(); 
			entity.Id = id;
			dbContext.Set<T>().Attach(entity);
			dbContext.Set<T>().Remove(entity);
			/*
				   dbContext.Set<T>().Attach(entity); // يربطه بالـ DbContext على إنه موجود في الداتابيز
				   dbContext.Set<T>().Remove(entity); // يعلّمه إنه هيتشال
				   يعني ده اكني بعرفه انه موجود ف لما ييجي يمسحه هيعمل تراك عليه بناء ع ال id وعلي ال dbContext اللي عملت بيها اتاش ؟
			 */
		}
	}
}
