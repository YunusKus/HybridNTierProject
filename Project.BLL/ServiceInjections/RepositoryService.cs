using Microsoft.Extensions.DependencyInjection;
using Project.DAL.Repositories.Abstracts;
using Project.DAL.Repositories.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BLL.ServiceInjections
{
    public static class RepositoryService
    {
        public static IServiceCollection AddRepServices(this IServiceCollection services)
        {
            /*
             
             *Transient => Bir Request'in ulastıgı Scope'un parametre kümesinde aynı tipten kac tane varsa o kadar instance alınır.. Manager ve Repository'ler icin anlamsızdır.. Cünkü bunlardan bir tanesi Request'teki scope icin yeterlidir.. 
             
             *Scoped => Bir Request'te Scope'un parametre kumesinde aynı tipte birden fazla parametre varsa bile 1 instance uzerinden calısırsınız.. Ancak bu Singleton degildir.. Cünkü Request'te isi bittigi zaman Garbage Collector Ram'den o instance'ı kaldırır.. Bir Request'in scope'unda aynı tipte birden fazla instance Repository'ler ve Manager'lar icin gerekli degildir.. O yuzden Scoped tercih edilir.. 
             
             *Singleton => Bir Request'in ulastıgı Scope'un parametre kumesinde bir tip goruldugu anda instance alınır ve program kapanıncaya kadar o Instance'tan devam edilir.. Manager ve Repository'ler icin cok tehlikelidir..
             
             */

            //Eger siz Generic bir Interface ile calısacaksanız bu AddScoped / AddTransient / AddSingleton metotlarına ilgili tipi typeof keyword'u ile belirtmelisiniz..

            services.AddScoped(typeof(IRepository<>),typeof(BaseRepository<>)); //Burada programa demek istedigimiz sey bir scope icerisinde ilgili Scope'a gelecek parametre generic bir IRepository ise bize generic bir BaseRepository instance'ı gonder diyoruz..

            services.AddScoped<IAppUserRepository, AppUserRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProfileRepository, ProfileRepository>();

            return services;
        }
    }
}
