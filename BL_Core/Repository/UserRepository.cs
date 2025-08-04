using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;
using BL_Core;
using DTO_s.User;

namespace BL_Core.Repository
{
    public class UserRepository : IUserRepository
    {
        public async Task<clsUsers> AddAsync(clsUsers user)
        {
            int UserID = clsUsersData.AddNewUser(new DTO_s.User.UsersDTO.CreateDTO(user.PersonID,
                user.UserName, user.Password, user.CreatedByUserID, user.Persmissions));

            if (UserID != -1)
            {
                user.UserID = UserID;
                return user;
            } else
                return null; 
            
        }

        public Task DeleteAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<clsUsers>> GetActiveUsersAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<clsUsers>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<clsUsers> GetByIdAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public async Task<UsersDTO> GetByUserNameAsync(string userName)
        {
            
            return await clsUsersData.GetUserByUserName(userName);    
        }

        public Task<bool> IsUserActiveAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(clsUsers user)
        {
            throw new NotImplementedException();
        }
    }
}
