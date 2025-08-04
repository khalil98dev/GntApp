using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_s;
using DAL_Core;
using System.Runtime.CompilerServices;
using static DTO_s.clsClientDto;

namespace BL_Core

{
    public class clsClient
    {

        public enum eMode { eAddnewClient=0,eUpdateClient=1}
        public eMode Mode { get; set; } 
        public int ClientID { get; set; }
        public int PersonID { get; set; }
        public int CityID { get; set; }
        public string CommercialNumber { get; set; }
        public double Sold { get; set; }
        public double Debt { get; set; }
        public byte Rate { get; set; }
        public int CreatedByUserID { get; set; }
        public int UpdatedByUserID { get; set; }
        public int DelegateID { get; set; }
        public bool IsActive { get; set; }


        public string Location { get; set; }    

        public clsClientDto ClientDTO { get; set; } 

        public clsDelegate DelegateInfo
        {
            get
            {
                return clsDelegate.Find(DelegateID);    
            }
        }

        public string DelegateCode
        {
            get
            {
                return DelegateInfo.DelCode;
            }
        }

        public clsPerosn PersonInformations
        {
            get
            {
                return clsPerosn.Find(PersonID);
            }
        }
                
           
        public clsClient(clsClientDto ClientDTO ) {

            this.ClientID = ClientDTO.ClientID??-1;
            this.PersonID = ClientDTO.PersonID??-1;
            this.CityID = ClientDTO.CityID??-1;
            this.CommercialNumber = ClientDTO.CommercialNumber;
            this.Sold = ClientDTO.Sold??-1;
            this.Debt = ClientDTO.Debt??-1;
            this.Rate =Convert.ToByte(ClientDTO.Rate??-1);  
            this.CreatedByUserID = ClientDTO.CreatedByUserID??-1;
            CreatedByUserID = ClientDTO.UpdatedByUserID??-1;
            this.DelegateID = ClientDTO.DelegateID;
            this.Location = ClientDTO.Location;
            this.IsActive = ClientDTO.IsActive;
            Mode = eMode.eUpdateClient;
        }

        public clsClient(int ClientID, int PersonID, int CityID, string CommercialNumber,
            double Sold, double Debt, byte Rate, int CreatedByUserID, int UpdatedByUserID,int DelegateID
            )  
        {
            this.ClientID = ClientID;
            this.PersonID = PersonID;
            this.CityID = CityID;
            this.CommercialNumber = CommercialNumber;
            this.Sold = Sold;
            this.Debt = Debt;
            this.Rate = Rate;
            this.CreatedByUserID = CreatedByUserID;
            CreatedByUserID = UpdatedByUserID;
            this.DelegateID = DelegateID; 
            Mode = eMode.eUpdateClient;
        }


        public clsClient()
        {
            this.ClientID = -1;
            this.PersonID = -1;
            this.CityID = -1;
            this.CommercialNumber = "";
            this.Sold = -1;
            this.Debt = -1;
            this.Rate = 0;
            this.CreatedByUserID = -1;
            CreatedByUserID = -1;
            this.DelegateID = -1;
            Mode = eMode.eAddnewClient;
        }


        private bool AddNewClient()
        {

            return (this.ClientID =  ClientData.AddNewClient(new clsClientDto.CreateClientDTO(
                PersonID, CityID,
                CommercialNumber, Sold, Debt, Rate, CreatedByUserID,DelegateID,Location))) != -1;
        }

        private bool UpdateClientInfo()
        {
            return ClientData.UpdateClient(new clsClientDto.UpdateClientDTO(ClientID, CityID, CommercialNumber,
                UpdatedByUserID,Location,DelegateID));
        }

        public bool Save()
        {
            switch (Mode)
            {
                case eMode.eAddnewClient:
                    if (AddNewClient())
                    {
                        Mode = eMode.eUpdateClient;
                        return true;
                    }
                    else return false; 
                    break;
                case eMode.eUpdateClient:
                    return UpdateClientInfo();
                    break;
                default:
                    return false; 
            }
        }

        static public clsClient Find(int ClientID)
        {
            clsClientDto Clientdto = ClientData.GetClientByClinetID(ClientID);

            if (Clientdto.ClientID != null)
            {
                return new clsClient(Clientdto);
            }
            else return null; 
        }

        static public bool UpdateClientSold(int ClientID,double NewSold,int UpdatedByUserID)
        {
            return ClientData.UpdateClientSold(ClientID, NewSold, UpdatedByUserID); 
        }
         
        public bool UpdateClientSold(double NewSold, int UpdatedByUserID)
        {
            return UpdateClientSold(this.ClientID,NewSold, UpdatedByUserID);
        }


        static public bool UpdateClientDebt(int ClientID, double NewDebt, int UpdatedByUserID)
        {
            return ClientData.UpdateClientDebt(ClientID, NewDebt, UpdatedByUserID);
        }

        public bool UpdateClientDebt(double NewSold, int UpdatedByUserID)
        {
            return UpdateClientDebt(this.ClientID, NewSold, UpdatedByUserID);
        }

        static public bool SetClientActive(int ClientID,int UpdatedByUserID)
        {
            return ClientData.SetClientActive(ClientID, UpdatedByUserID);
        }

        public bool SetClientActive(int UpdatedByUserID)
        {
            return SetClientActive(this.ClientID, UpdatedByUserID);
        }

        public static bool DeleteClient(int ClientID)
        {
            return ClientData.DeleteClient(ClientID);
        }

        public bool DeleteClient()
        {
            return DeleteClient(this.ClientID);
        }

        static public List<clsClientDto.ClientSimpleRecordDTO> GetClientInformation()
        {
            return ClientData.GetSimpleClientData();
        }

        static public List<clsClientDto.ClientSimpleRecordDTO> GetClientsInformationByDelegateID(int DelegateId)
        {
            return ClientData.GetClientsByDelegateID(DelegateId);
        }


        static public List<ClientRecordDto> ClientRecords()
        {
            return ClientData.GetClientRecords();
        }  
        public List<SalesOverViewRecord> SalesOverView()
        {
            return ClientData.GetClientSalesOverView(this.ClientID);
        }


    }
}
