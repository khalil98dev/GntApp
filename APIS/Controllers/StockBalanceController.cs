using BL_Core;
using DTO_s;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIS.Controllers
{
    [Route("api/StockBalance")]
    [ApiController]
    public class StockBalanceController : BaseController
    {
        //Stack of the delegate 

        [HttpGet("GetStockArticles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<IEnumerable<ArticlesDTO.ArticlesListDTO>> GetStockArticles()
        {

            clsDelegate CurrentDel = clsDelegate.Find(DelegateID);

            if (CurrentDel == null) {

                return NotFound(
                    new
                    {
                        Message = "This user not relied with any delegate", 
                        Seccess = false
                    }

                    );
            }

            List<ArticlesDTO.ArticlesListDTO> Articles = CurrentDel.StockBalance();


            if (Articles.Count <= 0)
            {
                return NotFound("This Delegate Ther stock is Empty!");
            }

            return Ok(Articles);

        }


        [HttpGet("StockStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<JsonContent> IsEmpty()
        {

            clsDelegate CurrentDel = clsDelegate.Find(DelegateID);

            if (CurrentDel == null)
            {

                return NotFound(
                    new
                    {
                        Message = "This user not relied with any delegate",
                        Seccess = false
                    }

                    );
            }

            List<ArticlesDTO.ArticlesListDTO> Articles = CurrentDel.StockBalance();


            return Ok(
                new
                {
                    Status = (Articles.Count < 1) ? "This Stock Is Empty!": "Rest Items",
                    BoleanResult = Articles.Count < 1
                }
                );

        }
    }
}
