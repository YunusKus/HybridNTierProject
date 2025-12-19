using Microsoft.AspNetCore.Identity;
using Project.DAL.ContextClasses;
using Project.DAL.Repositories.Abstracts;
using Project.ENTITIES.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DAL.Repositories.Concretes
{
    public class AppUserRepository : BaseRepository<AppUser>, IAppUserRepository
    {
        //Todo : Kendimize ozel CRUD islemleri
        //Kendinize ozel CRUD islemlerinin yine olması gerekir..

        UserManager<AppUser> _userManager;

        public AppUserRepository(MyContext db, UserManager<AppUser> userManager) : base(db)
        {
            _userManager = userManager;
        }

        public async Task<bool> AddUser(AppUser user)
        {
            //Todo : Refactoring AppUser yerine UserRegisterRequestModel kullanın..
            IdentityResult result = await _userManager.CreateAsync(user, user.PasswordHash);
            if(result.Succeeded) return true;
            return false;
        }
    }
}
