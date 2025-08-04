using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;
using DTO_s;
using Microsoft.AspNetCore.Authentication.OAuth.Claims;

namespace BL_Core
{
    public class clsStockLocation
    {
        public enum eMode { eAddNew=0,eUpdate=1} 

        public eMode Mode { get; set; }
        public int LocationID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public byte LocationType { get; set; }
        public int? CreatedByUserID { get; set; }
        public int? UpdatedByUserID { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public List<ArticlesDTO.ArticlesListDTO> ArticlesList
        {
            get
            {
                return clsStockLocationsData.GetStockBalancesByLocationID(LocationID);
            }
        }
        public clsStockLocation() 
        { 
            LocationID = 0;
            Name = string.Empty;
            Description = string.Empty;
            LocationType= 0;
            CreatedByUserID = -1;
            UpdatedByUserID = -1;
            IsActive = false;
            IsDeleted = false;
            Mode = eMode.eAddNew;
        }

        public clsStockLocation(int LocationID, string Name, string Description,
            byte LocationType, int? CreatedByUserID, int? UpdatedByUserID, bool IsActive, bool IsDeleted
            )
        {
            this.LocationID = LocationID;
            this.Name = Name;
            this.Description = Description;
            this.LocationType = LocationType;
            this.CreatedByUserID = CreatedByUserID;
            this.UpdatedByUserID = UpdatedByUserID;
            this.IsActive = IsActive;
            this.IsDeleted = IsDeleted;
            Mode = eMode.eUpdate;   
        }


        private bool _AddNew()
        {
            int StokLocationID = -1;

            StokLocationID =  clsStockLocationsData.AddNewStockLocations(new StockLocationsDTO.Add(Name, this.Description, LocationType, CreatedByUserID));
       
        return StokLocationID!=-1;
        
        }

        private bool _Update()
        {
            return clsStockLocationsData.UpdateStockLocations(new StockLocationsDTO.Update(LocationID,Name,Description,LocationType,UpdatedByUserID));
        }

        public bool Save()
        {
            switch (Mode)
            {
                case eMode.eAddNew:
                    if (_AddNew())
                    {
                        this.Mode = eMode.eUpdate;
                        return true;
                    }
                    else
                        return false; 
                 
                case eMode.eUpdate:
                    return _Update();   
                default:
                    break;
            }
            return false;
        }

        public bool Delete()
        {
            return clsStockLocationsData.DeleteStockLocations(LocationID);
        }

        static public bool Delete(int LocationID)
        {
            return clsStockLocationsData.DeleteStockLocations(LocationID);
        }

        static public clsStockLocation Find(int LocationID)
        {
            StockLocationsDTO stkDto = clsStockLocationsData.GetStockLocationsByID(LocationID);

            if (stkDto == null)
                return null;

            return new clsStockLocation(stkDto.LocationID, stkDto.Name, stkDto.Description, stkDto.LocationType,
                stkDto.CreatedByUserID, stkDto.UpdatedByUserID, stkDto.IsActive??false, stkDto.IsDeleted??false);      
        }

        public bool IsEmpty()
        {
            return ArticlesList.Count < 1;
        }


    }
}
