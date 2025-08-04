using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;

namespace BL_Core
{
    public class clsEmployee
    {
        public enum eMode { eAddNew=0,eUpdate=1} 
        public eMode Mode { get; set; } 

        public int EmployeeID { get; set; }
        public int PersonID { get; set; }
        public int DepartementID { get; set; }
        public DateTime? HiringDate { get; set; }
        public int? ManagerID { get; set; }
        public decimal? Salary { get; set; }
        public string JobTitle { get; set; }
        public string EmergencyContact { get; set; }
        public bool? Status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? CreatedByUserID { get; set; }
        public int? UpdatedByUserID { get; set; }
        public bool? IsDeleted { get; set; }

        public clsPerosn PersonInformations
        {
            get
            {
                return clsPerosn.Find(PersonID);
            }
        }

        public clsEmployee() 
        {
            this.EmployeeID = -1;
            this.PersonID = -1;
            this.DepartementID = -1;
            this.HiringDate = DateTime.UtcNow;
            this.ManagerID = -1;
            this.Salary = 0;
            this.JobTitle = string.Empty;
            this.EmergencyContact = string.Empty;
            this.Status = false;
            this.CreatedAt = DateTime.Now;
            this.CreatedByUserID = -1;
            this.UpdatedByUserID = -1;
            this.IsDeleted = false;
            this.Mode = eMode.eAddNew;
        }

        public clsEmployee(int employeeID, int personID, int departementID, DateTime? hiringDate, int? managerID, decimal? salary, string jobTitle, string emergencyContact, bool? status, DateTime? createdAt, int? createdByUserID, int? updatedByUserID, bool? isDeleted)
        {
            this.EmployeeID = employeeID;
            this.PersonID = personID;
            this.DepartementID = departementID;
            this.HiringDate = hiringDate;
            this.ManagerID = managerID;
            this.Salary = salary;
            this.JobTitle = jobTitle;
            this.EmergencyContact = emergencyContact;
            this.Status = status;
            this.CreatedAt = createdAt;
            this.CreatedByUserID = createdByUserID;
            this.UpdatedByUserID = updatedByUserID;
            this.IsDeleted = isDeleted;
            this.Mode = eMode.eUpdate;
        }


        private bool _AddNewEmployee()
        {
            int EmployeeID = clsEmployeesData.AddNewEmployees(new EmployeesDTO.AddEmployeeDTO(PersonID, JobTitle, CreatedAt ?? DateTime.Now,Salary??0,CreatedByUserID??-1,DepartementID,HiringDate?? DateTime.Now, ManagerID??-1)); 
            return EmployeeID != -1;
        }

        public bool Save()
        {
            switch(Mode)
            {
                case eMode.eAddNew: 
                    if(_AddNewEmployee())
                        return true;
                    else return false;
                case eMode.eUpdate:
                    return false;
            }

            return false;
        }

        static public clsEmployee Find(int EmployeeID)
        {
            EmployeesDTO empl = clsEmployeesData.GetEmployeesByID(EmployeeID);

            if (empl == null)
                return null;

            return new clsEmployee(EmployeeID, empl.PersonID, empl.DepartementID, empl.HiringDate, empl.ManagerID,
                empl.Salary, empl.JobTitle, empl.EmergencyContact, empl.Status, empl.CreatedAt, empl.CreatedByUserID,
                empl.UpdatedByUserID, empl.IsDeleted);
        }
    }
}
