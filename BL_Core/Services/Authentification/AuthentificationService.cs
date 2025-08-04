using BL_Core.Common.Authentification;
using BL_Core.Repository;
using DTO_s.User;



namespace BL_Core.Services.Authentification
{
    

    public class AuthentificationService : IAuthentificationService

    {

        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        private readonly IUserRepository _userRepository; 

        public AuthentificationService(IJwtTokenGenerator jwtTokenGenerator
            ,IUserRepository userRepository)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
            _userRepository = userRepository;
        }

        public AuthentificationResult Register(clsUsers RegUser)
        {

            // 1. If the User Exists by user name 

            int _DelID = -1; 

            if (_userRepository.GetByUserNameAsync(RegUser.UserName).Result is not null) 
            {
                throw new Exception("The user name is already exixts");
            }


            var User = new clsUsers
            {
                PersonID = RegUser.PersonID,
                UserName = RegUser.UserName,
                Password = RegUser.Password,
                Persmissions = RegUser.Persmissions
            };



            _userRepository.AddAsync(User);

            //User.CreatedByUserID = User.UserID;

            //_userRepository.UpdateAsync(User);  

            if(RegUser.Persmissions == 2500)
            {
                //Create Employee 
                clsEmployee emp = new clsEmployee();
                emp.JobTitle = "Delegate"; 
                emp.PersonID = User.PersonID;
                emp.CreatedAt = DateTime.Now;   

                if(!emp.Save())
                {
                    throw new Exception("Error occured on Created new employee");
                }

                // Create Stock Location 

                clsStockLocation stk = new clsStockLocation
                             {
                                 Name = $"{emp.PersonInformations.PeopleDTO.LastName}_stk",
                                 CreatedByUserID = User.UserID,
                                 LocationType = 1,
                                 Description=$"{emp.PersonInformations.FullName} Stock Location"
                                 
                             };

                if (!stk.Save())
                {
                    throw new Exception("Error occured on Created new Stock Location");
                }
                    
                  

                clsDelegate del = new clsDelegate(
                    User.PersonID,
                    emp.EmployeeID,
                    "COM-",
                    stk.LocationID
                    );

                if(!del.Save())
                {
                    throw new Exception("Error occured on Created new Delegate");
                }



                _DelID = del.DelegateID;

            }


            //3.Generate Token  


            var token = _jwtTokenGenerator.GenerateToken(User); 

            
            return new AuthentificationResult(
                User,
                _DelID,
                token
                );
        }

        public AuthentificationResultDTO Login(string userName, string Password)
        {
            
            // 1. If the User Exists by user name 

            if (_userRepository.GetByUserNameAsync(userName).Result is not UsersDTO user)
            {
                throw new Exception("There is no user with this user name");
            }

            //2. validate password  

            if (user.Password != Password)
            {
                throw new Exception("Password incorrect"); 
            }

            var token = _jwtTokenGenerator.GenerateToken(user);

            var del = clsDelegate.GetDelegateByPersonID(user.PersonID);

            if (del.DelegateID == 0 || del.DelegateID == -1|| del == null)
            {
                throw new Exception("There no Delegate exists with this User Cardinality"); 
            }

            if (del.IsActive == false)
            {
                throw new Exception("This Delegate is not active");
            }



            return new AuthentificationResultDTO(
                user,
                del.DelegateID,
                token
                );
        }
    }
}
