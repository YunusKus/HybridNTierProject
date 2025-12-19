using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Project.DAL.ContextClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Project.BLL.ServiceInjections
{ 
    //DbContextPool'umuz boylece StartUp'da DAL'den bir sınıfı kullanmaktan ziyade sadece BLL'deki bu yaratılmıs olan class'ın kurallarıyla bir Service Entegrasyonu yapacaktır..
    public static class DbContextService
    {
        public static IServiceCollection AddDbContextService(this IServiceCollection services) //Neden basına this yazdım ??
        {
            //Neden ServiceProvider ? => 
            //Çünkü biz bu noktada aslında bir Core.MVC platformundaki startup dosyasında degiliz..Dolayısıyla oradaki hazır service elimizde yok..Biz o yapıları ayaga kaldırmak adına bir giris noktasına ihtiyac duyarız..Ve bu giris noktasını bana ServiceProvider nesnesi saglar
            ServiceProvider provider = services.BuildServiceProvider();

            //Sakın IConfiguration kullanırken Castle kutuphanesini kullanmayın.. Kullanacagınız kutuphane Microsoft.Extensions.Configuration olmak zorundadır..

            //Neden IConfiguration ?
            //IConfiguration sayesinde projenizin conf. bulundugu dosyalara ulasabiliyorsunuz..
            IConfiguration? configuration = provider.GetService<IConfiguration>();

            services.AddDbContextPool<MyContext>(opt => opt.UseSqlServer(configuration.GetConnectionString("MyConnection")).UseLazyLoadingProxies());

            return services;

        }

    }
}
