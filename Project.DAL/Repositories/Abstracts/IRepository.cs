using Project.ENTITIES.CoreInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Project.DAL.Repositories.Abstracts
{
    public interface IRepository<T> where T : IEntity //Neden buraya IEntity'den miras verdik ? 
        //Tamamen Identity kutuphanesiyle alakalı, AppUser class'ı yetim kalırdı ?!..

    //When U will get into the company and stuff ; you will expected to write code, than why what the hell on earth they gonna pay U for ? - Well when these times came (hopefully) than you ain't gonna have time for search hours and hours for ur questions..
    //Sure we will started from .NET Framework but definitely NOT now !!..

    //Todo : 1
    {
        //List Commands

        List<T> GetAll();
        List<T> GetActives();
        Task<List<T>> GetActivesAsync();
        List<T> GetPassives();
        List<T> GetModifieds();

        //Modify Commands
        void Add(T item);
        Task AddAsync(T item);
        void AddRange(List<T> list);
        Task AddRangeAsync(List<T> list);
        void Delete(T item);
        void DeleteRange(List<T> list);
        Task UpdateAsync(T item);
        Task UpdateRangeAsync(List<T> list);
        void Destroy(T item);
        void DestroyRange(List<T> list);

        //Linq Commands
        List<T> Where(Expression<Func<T,bool>> exp);
        bool Any(Expression<Func<T,bool>> exp);
        Task<bool> AnyAsync(Expression<Func<T, bool>> exp);
        T FirstOrDefault(Expression<Func<T,bool>> exp);
        Task<T> FirstOrDefaultAsync(Expression<Func<T,bool>> exp);
        object Select(Expression<Func<T, object>> exp);
        IQueryable<X> Select<X>(Expression<Func<T, X>> exp);

        //Find Command
        Task<T> FindAsync(int id);
        //Last Datas
        List<T> GetLastDatas(int count);
        //First Datas
        List<T> GetFirstDatas(int count);
    
    }
}
