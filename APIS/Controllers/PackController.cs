using BL_Core;
using DTO_s;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIS.Controllers
{
    [Route("api/Pack")]
    [ApiController]
    public class PackController : ControllerBase
    {
        [HttpGet("GetArticlesByPackID/{PackID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<IEnumerable<ArticlesDTO.ArticlesListDTO>> GetArticlesByPackID(int PackID)
        {
            clsPack Articles = clsPack.Find(PackID);

            if (Articles == null || Articles.PackArticles.Count <= 0)
            {
                return NotFound(
                    new 
                    {
                        Result ="Empty Pack", 
                        Message="This Pack has no articles"

                    });
            }

            return Ok(Articles.PackArticles);

        }

        [HttpGet("GetAllPacks")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<IEnumerable<PackDTO>> GetAllPacks()
        {
            var  Packs = clsPack.GetAllPacks();

            if (Packs.Count() <= 0 || Packs == null)
            {
                return NotFound(
                    new
                    {
                        Result = "No Pack Found",
                        Message = "Opps, it look like there is no pack available right now"

                    });
            }

            return Ok(Packs);

        }

    }
}
