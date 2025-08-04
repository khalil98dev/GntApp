using APIS.ApisKey;
using BL_Core;
using DTO_s;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static DTO_s.clsClientDto;

namespace APIS.Controllers
{
    [ApiController]
    [Route("api/ClientsApis")]

    public class ClientsApi_s : BaseController
    {
        [HttpGet("GetClientsInformations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<IEnumerable<clsClientDto.ClientSimpleRecordDTO>> GetClientsInformations()
        {
            List<clsClientDto.ClientSimpleRecordDTO> Clients = clsClient.GetClientInformation();

            if (Clients.Count <= 0)
            {
                return NotFound("There is no Client yet");
            }

            return Ok(Clients);

        }

        [HttpGet("GetClientsByDelegateID/{DelegateID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public ActionResult<IEnumerable<ClientSimpleRecordDTO>> GetClientsInformations(int DelegateID)
        {
            List<ClientSimpleRecordDTO> Clients = clsClient.GetClientsInformationByDelegateID(DelegateID);

            if (Clients.Count <= 0)
            {
                return NotFound("There is no Client yet");
            }

            return Ok(Clients);

        }

        [HttpPost("AddNewClient")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult <int> AddNewClient(CreateClientDTO NewClient)
        {
            if (NewClient == null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Messgae = "Verify Data ",
                    ClienID = -1 
                });
            }


            clsClient Client = new clsClient
            {
                PersonID = NewClient.PersonID,
                CityID = NewClient.CityID,
                CommercialNumber = NewClient.CommercialNumber,
                Sold = NewClient.Sold,
                Debt = NewClient.Debt,
                Rate = NewClient.Rate,
                CreatedByUserID = NewClient.CreatedByUserID
            };

            if (NewClient.DelegateID == 0 || NewClient.DelegateID == -1)
            {
                Client.DelegateID = DelegateID; 
            }


            if (Client.Save())
            {
               return Ok(
                    new
                    {
                        Success = true,
                        Messgae = "Client added Successefylly",
                        ClientID = Client.ClientID,

                    });


            }
            else
            {
                return BadRequest(
                    new
                    {
                        Success = false,
                        Messgae = "Client not added"
                    }
                    );
            }

        }


        [HttpPut("UpdateClientInformations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<bool> UpdateClient(UpdateClientDTO UpdatedClient)
        {
            var Client = clsClient.Find(UpdatedClient.ClientID);
            Client.ClientID = UpdatedClient.ClientID;
            Client.UpdatedByUserID = UpdatedClient.UpdateByUserID;
            Client.CommercialNumber = UpdatedClient.CommercilaNumber;
            Client.CityID = UpdatedClient.CityID;

            if (Client.Save())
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


        [HttpPut("UpdateClientSold")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<bool> UpdateClientSold(UpdateClientSold Updated)
        {



            if (clsClient.UpdateClientSold(Updated.ClientID, Updated.NewSold, Updated.UpdatedByUserID))
            {
                return Ok(true);
            }
            else
            {

                return BadRequest(false);
            }
        }

        [HttpPut("UpdateClientDebt")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<bool> UpdateClientDebt(UpdateClientDebt Updated)
        {

            if (clsClient.UpdateClientDebt(Updated.ClientID, Updated.NewDebt, Updated.UpdatedByUserID))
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

        [HttpDelete("DeleteClient/{ClientID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<bool> DeleteClient(int ClientID)
        {

            var Client = clsClient.Find(ClientID);

            if (Client == null)
            {
                return NotFound("Client not found");
            }


            if (clsClient.DeleteClient(ClientID))
            {

                return Ok("Client Deleted");

            }
            else
            {
                return BadRequest("Client cannot delete");
            }
        }


        [HttpGet("FindClientByID/{ClientID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        public ActionResult<clsClientDto> FindClient(int ClientID)
        {

            var Client = clsClient.Find(ClientID);

            if (Client == null)
            {
                return NotFound("Client not found");
            }

            return Ok(Client.ClientDTO);


        }



    }
}
