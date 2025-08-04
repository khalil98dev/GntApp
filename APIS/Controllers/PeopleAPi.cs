using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using DTO_s;
using BL_Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;

namespace APIS.Controllers
{
    [ApiController]
    [Route("api/PeopleManager")]
    
    public class PeopleAPi : ControllerBase
    {

        private readonly string _peopleFolderPath;

        private string _PersonImage {  get; set; }  

        public PeopleAPi(IOptions<ImagesDirectoryOptions> options)
        {
            _peopleFolderPath = options.Value.PeopleFolder;
        }



        [HttpGet("GetAllPeople", Name = "GetAllPeople")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
       
        // Method to get all students who passed
        public ActionResult<IEnumerable<PeopleDTO>> GetAllPeople()

        {
            // var passedStudents = StudentDataSimulation.StudentsList.Where(student => student.Grade >= 50).ToList();

            List<PeopleDTO> People = clsPerosn.GetAllPeopleDTOs();
            if (People.Count == 0)
            {
                return NotFound("No Person Found!");
            }

            return Ok(People); // Return the list of students who passed.
        }


     
        [HttpGet("Find/{id}", Name = "GetPersonById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<PeopleDTO> GetPersonById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            
            clsPerosn Person = clsPerosn.Find(id);

            if (Person == null)
            {
                return NotFound($"Person with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            PeopleDTO PDTO = Person.PeopleDTO;

            //we return the DTO not the student object.
            return Ok(PDTO);

        }

        //for add new we use Http Post
        [Authorize]
        [HttpPost("Addnewperson",Name = "AddPerson")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<PeopleDTO>> AddPerson(PeopleDTO newPersonDTO)
        {
            //we validate the data here
            if (newPersonDTO == null )
            {
                return BadRequest("Invalid Person data.");
            }

            //newStudent.Id = StudentDataSimulation.StudentsList.Count > 0 ? StudentDataSimulation.StudentsList.Max(s => s.Id) + 1 : 1;

            clsPerosn Person = new clsPerosn();
            Person.PeopleDTO = newPersonDTO;

            if(_PersonImage!=null && _PersonImage !=string.Empty)
            {
                Person.PeopleDTO.PicPath = _PersonImage;   
            }

            if(Person.Save())
            {
                newPersonDTO.PersonID = Person.PeopleDTO.PersonID;
                return CreatedAtRoute("GetPersonById", new { id = newPersonDTO.PersonID }, newPersonDTO);
            }else
            {
                return BadRequest(
                        new 
                        {
                            result = "Not Created"
                        }
                    
                    );
            }



           

        }


        [HttpPost("Upload")]
        public async Task<IActionResult> UploadPersonImage(IFormFile imageFile)
        {
            // Check if no file is uploaded
            if (imageFile == null || imageFile.Length == 0)
                return BadRequest("No file uploaded.");

            // Directory where files will be uploaded
            var uploadDirectory = _peopleFolderPath;

            // Generate a unique filename
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadDirectory, fileName);

            // Ensure the uploads directory exists, create if it doesn't
            if (!Directory.Exists(uploadDirectory))
            {
                Directory.CreateDirectory(uploadDirectory);
            }

            // Save the file to the server
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
                _PersonImage = filePath;
            }

            // Return the file path as a response
            return Ok(new { filePath });
        }


        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdatePerson")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PeopleDTO>> UpdatePerson(int id, PeopleDTO updatedPerson, IFormFile imageProphile)
        {
            if (id < 1 )
            {
                return BadRequest("Invalid Person data.");
            }

            //var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);

            clsPerosn Person = clsPerosn.Find(id);


            if (Person == null)
            {
                return NotFound($"Person with ID {id} not found.");
            }


            if (imageProphile != null || imageProphile.Length != 0)
            {
                if (!Directory.Exists(_peopleFolderPath))
                {
                    Directory.CreateDirectory(_peopleFolderPath);
                }

                string NewFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageProphile.FileName);
                var FilePath = Path.Combine(_peopleFolderPath, NewFileName);

                using (var stream = new FileStream(FilePath, FileMode.Create))
                {
                    await imageProphile.CopyToAsync(stream);

                }

                _PersonImage = FilePath;
                Person.PeopleDTO.PicPath = FilePath;
            }

            Person.PeopleDTO = updatedPerson;

            Person.PeopleDTO.PersonID = id;


            Person.Save();

            //we return the DTO not the full student object.
            return Ok(Person.PeopleDTO);

        }

        [Authorize]
        //here we use HttpDelete method
        [HttpDelete("{PersonID}", Name = "DeletePerson")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeletePerson(int PersonID)
        {
            if (PersonID < 1)
            {
                return BadRequest($"Not accepted ID {PersonID}");
            }

            

            if (clsPerosn.DeletePerson(PersonID))

                return Ok($"Person with ID {PersonID} has been deleted.");
            else
                return NotFound($"Person with ID {PersonID} not found. no rows deleted!");
        }

        [HttpGet("GetImage/{fileName}")]
        [Authorize]
        public IActionResult GetImage(string fileName)
        {
            // Directory where files are stored
            var uploadDirectory = @"C:\MyUploads";
            var filePath = Path.Combine(uploadDirectory, fileName);

            // Check if the file exists
            if (!System.IO.File.Exists(filePath))
                return NotFound("Image not found.");

            // Open the image file for reading
            var image = System.IO.File.OpenRead(filePath);
            var mimeType = GetMimeType(filePath);

            // Return the file with the correct MIME type
            return File(image, mimeType);
        }


        private string GetMimeType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();

            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                ".svg" => "image/svg+xml",
                ".pdf" => "application/pdf",
                ".txt" => "text/plain",
                ".html" => "text/html",
                ".json" => "application/json",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".zip" => "application/zip",
                ".rar" => "application/vnd.rar",
                _ => "application/octet-stream",
            };
        }


    }

}

