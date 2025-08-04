using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;
using DTO_s;

namespace BL_Core
{
    public class clsCity
    {
        static public int GetCityIDBy(string CityName)
        {
            return clsAlgeriaCityData.GetAllCityCodeByCityName(CityName);
        }

        static public List<string> GetAllWilayas()
        {
            return clsAlgeriaCityData.GetAllWilayas();
        }

        static public List<string> GetAllCitiesByWilayaCode(int WilayaCode)
        {
            return clsAlgeriaCityData.GetAllCitiesByWilayaCode(WilayaCode); 
        }

        static public List<string> GetAllCitiesByWilayaName(string WilayaName)
        {
            return clsAlgeriaCityData.GetAllCitiesByWilayaName(WilayaName);
        }

        static public int GetAllCityCodeByCityName(string CityName)
        {
            return clsAlgeriaCityData.GetAllCityCodeByCityName(CityName);
        }

        static public (string,string) GetWilayaAndCityNamesByCityID(int CityID)
        {
            return clsAlgeriaCityData.GetWilayaAndCityNamesByCityID(CityID);
        }

        static public List<AgeriaCitiesDTO> GetWilayaPerDelegateID(int DelegateID) 
        {
            return clsAlgeriaCityData.GetWilayaPerDelegate(DelegateID);
        }

    }
}
