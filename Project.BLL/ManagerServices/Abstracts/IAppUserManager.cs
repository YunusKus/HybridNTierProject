using Project.ENTITIES.CoreInterfaces;
using Project.ENTITIES.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BLL.ManagerServices.Abstracts
{
    public interface IAppUserManager : IManager<AppUser>
    {
        //Kendi olusturdugumuz metotları size kullandırmak istiyorum,
        //Bakalım siz böyle bir durumla karsılasıyorsanız ne yapacaksınız..
        //
        Task<bool> AddUser(AppUser user); 

    }
}
