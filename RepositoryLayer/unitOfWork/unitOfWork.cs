using CoreLayer.Models;
using RepositoryLayer.Data.Context;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.unitOfWork
{
	/// <summary>
	/// To Be Continue..
	/// </summary>
	public class UnitOfWork: IUnitOfWork
	{
		public UnitOfWork(ApplicationDbContext dbContext)
		{
			this.dbContext = dbContext;
		}
		//private readonly Dictionary<Type, object> _repo = new();
		private readonly ConcurrentDictionary<Type, object> _repo = new();

		private readonly ApplicationDbContext dbContext;

		public IGenericRepo<T> GetRepo<T>() where T : BaseClass<int>
		{
			//if (!_repo.TryGetValue(typeof(T), out var repo))
			//{
			//	 repo = new Repository<T>(dbContext);
			//	_repo[typeof(T)] =repo;
			//}
			//return (IGenericRepo<T>)repo;
			//return (IGenericRepo<T>)_repo.GetOrAdd(typeof(T), _ => new Repository<T>(dbContext));
			return (IGenericRepo<T>)_repo.GetOrAdd(typeof(T), _=>new Repository<T>(dbContext));//المعنى: "لو المفتاح مش موجود، أنشئ Repository جديد وقتها فقط".

		}
		public async Task<int> saveChangesAsync()
		{
			return await dbContext.SaveChangesAsync();
		}
	}
}
