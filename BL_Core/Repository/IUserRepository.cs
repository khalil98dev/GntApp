using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL_Core;
using DTO_s.User;


namespace BL_Core.Repository 
{
    public interface IUserRepository
    {
        Task<clsUsers> GetByIdAsync(int userId);

        Task<UsersDTO> GetByUserNameAsync(string userName);


        Task<IEnumerable<clsUsers>> GetAllAsync();
        Task<clsUsers> AddAsync(clsUsers user);
        Task UpdateAsync(clsUsers user);
        Task DeleteAsync(int userId);

        // Business-specific queries
        Task<IEnumerable<clsUsers>> GetActiveUsersAsync();    
        Task<bool> IsUserActiveAsync(int userId);


    }
}
