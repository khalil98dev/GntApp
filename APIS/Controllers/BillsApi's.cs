using APIS.ApisKey;
using BL_Core;
using DAL_Core;
using DTO_s;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using static DTO_s.clsClientDto;

namespace APIS.Controllers
{
    [ApiController]
    [Route("api/Bills")]
    
    public class BillsApi_s : ControllerBase
    {
        [HttpGet("GetAllBills")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public async Task<ActionResult<IEnumerable<BillsDTO>>> GetAllBills()
        {
            List<BillsDTO.BillInfoDTO> Bills = await clsBill.GetAllBillsAsync();

            if (Bills.Count <= 0)
            {
                return NotFound("There is no Bill yet");
            }

            return Ok(Bills);

        }

        [HttpGet("GetBillInformationByBillID/{BillID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public async Task<ActionResult<BillsDTO.BillInfoDTO>> GetClientsInformations(int BillID)
        {

            var FoundedBill = clsBill.Find(BillID); 
            

            if (FoundedBill == null)
            {
                return NotFound( new
                {
                    Result="Not Found", 
                    Message =$"Bill With ID = {BillID} Not Exists"
                });

            }

            BillsDTO.BillInfoDTO Bills = await clsBill.GetBillInformationByBillID(BillID);
            return  Ok(
                new
                {
                    Result = "Founded",
                    BillHeader = Bills, 
                    BillArticles = FoundedBill.ArticleList
                }
                
                
                );

        }

        [HttpPost("AddNewBill")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<int> CreateBill(BillsDTO.CreateBillDTO NewBill)
        {




            if (NewBill == null)
            {
                return BadRequest(
                    new
                    {
                        Seccess=false, 
                        Message="Invalid data inserted"
                    }
                    
                    );

            }

            clsBill Bill = new()
            {
                BillType = NewBill.BillType,
                PaidAmmount = NewBill.PaidAmmount,
                RestAmmount = NewBill.RestAmmount,
                Notes = NewBill.Notes,
                CreatedByUserID = NewBill.CreatedByUserID,
                ClientID = NewBill.ClientID,
                DelegateID = NewBill.DelegateID,
                StoreID = NewBill.StoreID,
                CurrentList = NewBill.ListArticles

            }; 

            if (Bill.Save())
            {
                
                return Ok(new
                {
                    success = true,
                    message = "New bill added",
                    id = Bill.BillID
                });
            }
            else
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Error when Try to create bill",
                    id = Bill.BillID
                });
            }

        
        
         }

        [HttpPut("UpdateBill")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<bool> UpdateBill(BillsDTO.UpdateBillDTO Updated)
        {

            var Bill = clsBill.Find(Updated.BillID); 

            if (Bill == null)
            {
                return NotFound(
                    new { 
                         Resualt = false,
                         Message=$"Error,There is not Bill with Bill ID {Updated.BillID}Check Bill ID"
                         }
                    );
            }

                          Bill.BillType = Updated.BillType;
                          Bill.Status = (clsBill.eStatus)Updated.Status;
                          Bill.PaidAmmount = Updated.PaidAmmount;
                          Bill.RestAmmount = Updated.RestAmmount;
                          Bill.Notes = Updated.Notes;
                          Bill.UpdatedByUserID = Updated.UpdatedByUserID;
                          Bill.CurrentList = Updated.ListArticles;  
                            


            if (Bill.Save())
            {
                return Ok(
                    new
                    {
                        Result = true,
                        Message = "Bill Updated"
                    }           
                    );

            }
            
            else
            {
                return BadRequest(
                    new
                    {
                        Result=false,
                        Message="Bill not Updated"
                    }
                    
                    );
                
            }
        }

        [HttpDelete("DeleteBill/{BillID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<bool> DeleteBill(int BillID)
        {

            var Bill = clsBill.Find(BillID);

            if (Bill == null)
            {
                return NotFound("Client not found");
            }


            if (clsBill.Delete(BillID))
            {

                return Ok("Bill Deleted");

            }
            else
            {
                return BadRequest("Bill cannot delete");
            }
        }


        [HttpDelete("CancelBill/{BillID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<bool> CancellBill(int BillID)
        {

            var Bill = clsBill.Find(BillID);

            if (Bill == null)
            {
                return NotFound(new
                {
                    Result = false,
                    Message = "Bill Not found"
                });
            }


            if (Bill.Cancel())
            {

                return Ok(new
                {
                    Result = true,
                    Message = "Bill cancelled"
                });

            }
            else
            {
                return BadRequest(new
                {
                    Result = false,
                    Message = "cannot cancell Bill"
                });
            }
        }

    }
}
