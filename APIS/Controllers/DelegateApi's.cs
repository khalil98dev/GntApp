using BL_Core;
using DTO_s;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DTO_s;
using APIS.ApisKey;
using System.Runtime.ExceptionServices;
using static DTO_s.clsClientDto;
using System.Security.Cryptography.X509Certificates;
using static DTO_s.DelegateDTO;
using Microsoft.AspNetCore.Authorization;
namespace APIS.Controllers
{
    [ApiController]
    [Route("api/DelegateApis")]

    public class DelegateApi_s : BaseController
    {
        [HttpGet("FindDelegateByID/{Delegate}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<DelegateDTO>Find(int Delegate)
        {

            var DelegateInfo = clsDelegate.GetDelegateByID(Delegate);

            if (DelegateInfo.DelegateID == null)
            {
                return NotFound(new
                {
                    Result = false,
                    Message = "Delegate nt found"
                });
            }
            return Ok(DelegateInfo);
        }

        [HttpGet("DelegateInformations/{Delegate}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<DelegateInformationsDTO> GetDelegateInfoByID(int Delegate)
        {

            var DelegateInfo = clsDelegate.GetDelegateInformations(Delegate);

            if (DelegateInfo.DelegateID == null)
            {
                return NotFound("Client not found");
            }

            return Ok(DelegateInfo);


        }

        [HttpPost("AddNewDelegate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<int> AddNewDelegate(AddNewDelegateDTO NewDelegate)
        {
            if (NewDelegate == null)
            {
                return BadRequest("Invalid Delagate Data");

            }

            clsDelegate del = new clsDelegate
            {
                EmployeeID = NewDelegate.EmployeeID,
                DelCode = NewDelegate.DelCode,
            };

            if (del.Save())
            {
                Ok($"New Delegate ID:{del.DelegateID}");
                return del.DelegateID;

            }
            else
            {
                return -1;
            }

        }

        [HttpDelete("DeleteDelegate/{DelegateID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<bool> DeleteClient(int DelegateID)
        {

            var Del = clsDelegate.Find(DelegateID);

            if (Del == null)
            {
                return NotFound("Client not found");
            }


            if (clsDelegate.Delete(DelegateID))
            {

                return Ok("Client Deleted");

            }
            else
            {
                return BadRequest("Client cannot delete");
            }
        }

        [HttpPut("UpdateDelegate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<bool> UpdateClient(UpdateDelegateDTO UpdatedDel)
        {
            clsDelegate Del = clsDelegate.Find(UpdatedDel.DelegateID);

            if(Del == null )
            {
                return NotFound("There is no delegate with this ID, please try with another ID");
            }

            Del.DelCode = UpdatedDel.DelCode;

            if (Del.Save())
            {

                Ok("Client Updated");
                return true;

            }
            else
            {
                BadRequest("Client not updated");
                return false;
            }
        }

        [HttpGet("GetDelegatesInformations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<IEnumerable<DelegateInformationsDTO>> GetDelegatesInfo()
        {
            List<DelegateInformationsDTO> Clients = clsDelegate.GetAllDelegatesInfrmations();

            if (Clients.Count <= 0)
            {
                return NotFound("There is no Client yet");
            }

            return Ok(Clients);

        }


        [HttpGet("GetAllArticles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<IEnumerable<ArticlesDTO.ArticlesListDTO>> GetAllArticles()
        {
            List<ArticlesDTO.ArticlesListDTO> Articles = clsArticle.GetAllArticles();

            if (Articles.Count <= 0)
            {
                return NotFound("There is no Article yet");
            }

            return Ok(Articles);

        }


        [HttpGet("GetArticleByID/{ArticleID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<ArticlesDTO.ArticlesListDTO> GetArticleByID(int ArticleID)
        {
            ArticlesDTO.ArticlesListDTO  Article = clsArticle.GetArticleByID(ArticleID);

            if (Article== null)
            {
                return NotFound("Article Not Found");
            }

            return Ok(Article);

        }

        [HttpGet("GetArticlesByFamillyID/{FamillyID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<IEnumerable<DelegateInformationsDTO>> GetArticleByFamilyID(int FamillyID)
        {
            List<ArticlesDTO.ArticlesListDTO> Articles = clsArticle.GetArticlesByFamillyID(FamillyID);

            if (Articles.Count <= 0)
            {
                return NotFound("There is no Article yet");
            }

            return Ok(Articles);

        }


        [HttpGet("GetArticlesByFamillyName/{FamillyName}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<IEnumerable<DelegateInformationsDTO>> GetArticleID(string FamillyName)
        {
            List<ArticlesDTO.ArticlesListDTO> Articles = clsArticle.GetArticlesByFamilyName(FamillyName);

            if (Articles.Count <= 0)
            {
                return NotFound("There is no Article yet");
            }

            return Ok(Articles);

        }


        [HttpGet("GetBillsHistory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<IEnumerable<BillsDTO.BillHistory>> GetBillHistory()
        {
            List<BillsDTO.BillHistory> Bills = clsBill.GetBillsHistoryByDelegateID(DelegateID);

            if (Bills.Count <= 0)
            {
                return NotFound("There is no History yet");
            }

            return Ok(Bills);

        }

        //GetWilayaPerDelegateID


        [HttpGet("GetWilayaRelated")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<IEnumerable<BillsDTO.BillHistory>> GetWilayaRelated()
        {
           var Wilayas = clsCity.GetWilayaPerDelegateID(DelegateID);

            if (Wilayas.Count <= 0)
            {
                return NotFound(new
                {
                    result=true,
                    message="There is no Wilaya relate to this Delegate yet or the delegate an inActive"
                });
            }

            return Ok(new
            {
             result=true,
               WilayasList = Wilayas,
               Message= $"There is {Wilayas.Count} related to this Delegate"
            });

        }


    }


}
