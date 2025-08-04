using BL_Core;
using DTO_s;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIS.Controllers
{
    [Route("api/AlgerienCities")]
    [ApiController]
    public class CitiesController : ControllerBase
    {
        [HttpGet("GetAllCitiesByWillaya/{WilayaID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
       
        public ActionResult<IEnumerable<string>> GetAllCitiesByWillaya(int WilayaID)
        {
           var Cities = clsCity.GetAllCitiesByWilayaCode(WilayaID);

            if (Cities.Count<=0)
            {
                return NotFound(
                    new
                    {
                        result ="Check the sended code",
                        Message =$"There is no wilaya with ID {WilayaID}"
                    }
                );
            }

            return Ok(Cities);

        }


        [HttpGet("GetAllWilaya")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        
        public ActionResult<IEnumerable<string>> GetAllWillaya()
        {
            var wailays = clsCity.GetAllWilayas();

            if (wailays.Count <= 0)
            {
                return NotFound(
                    new
                    {
                        result = "bad result :-(",
                        Message = $"There is no wilaya found :-("
                    }
                );
            }

            return Ok(wailays);

        }


        [HttpGet("GetAllCitiesByWilayaName/{WilayaName}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        
        public ActionResult<IEnumerable<string>> GetAllCitiesByWilayaName(string WilayaName)
        {
            var Cities = clsCity.GetAllCitiesByWilayaName(WilayaName);

            if (Cities.Count <= 0)
            {
                return NotFound(
                    new
                    {
                        result = "Check the sended code",
                        Message = $"There is no wilaya with name {WilayaName}"
                    }
                );
            }

            return Ok(Cities);

        }


        [HttpGet("GetCityIDByCityName/{CityName}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<int> GetCityIDByCityName(string CityName)
        {
            var Cities = clsCity.GetCityIDBy(CityName);

            if (Cities ==0 || Cities ==-1 )
            {
                return NotFound(
                    new
                    {
                        result = "Check the sended name",
                        Message = $"There is no city with name {CityName}"
                    }
                );
            }

            return Ok(
                new
                {
                    CityID = Cities, 
                    result="founded",
                    Seccess= true
                }
                 
                );

        }

    }
}
