
using AutoMapper;
using BL.BL.Interface;
using BL.BL.Service;
using COMMAN_UTILITY;
using COMMAN_UTILITY.Logger;
using DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Banking_TEST.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class BankController : ControllerBase
    {
        #region "Properties"

        private readonly IMapper mapper;
        private readonly IConfiguration config;
        private readonly IWebHostEnvironment host;
        private readonly IMessageLogger messageLogger;
        private IBankService service;

        #endregion

        public BankController(IMapper mapper, IConfiguration config, IWebHostEnvironment host, IMessageLogger messageLogger)
        {
            this.mapper = mapper;
            this.config = config;
            this.host = host;
            this.messageLogger = messageLogger;
           
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromForm] BankDTO bankDTO, [FromForm ] IFormFile file)
        {
            try
            {
                var fileservice = new FileService(config);
                var staticfilepath = config.GetSection("staticFile:Path").Value;


                var uplodedfilepath = await fileservice.SaveFileAsync(file, "Bank", "", staticfilepath??"");
                bankDTO.Image = uplodedfilepath;

                service = new BankService(mapper, config, messageLogger);
                var addedBank = await service.AddBanksp(bankDTO);
                if (addedBank == null) return BadRequest("Could not add ");
                return Ok(addedBank);
            }
            catch (Exception ex)
            {
                return StatusCode(500);
            }
        } 

        [HttpPost("AddCollege")]
        public async Task<IActionResult> AddCollege([FromBody] BankDTO BankDTO)
        {
            try
            {
                service = new BankService(mapper, config, messageLogger);
                var addedBank = await service.AddBank(BankDTO);
                if (addedBank ==null) return BadRequest("Could not add ");
                return Ok(addedBank);
            }
            catch (Exception ex)
            {
                return StatusCode(500);
            }
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] BankDTO BankDTO)
        {
            try
            {
                service = new BankService(mapper, config, messageLogger);
                var DeleteBank = await service.Delete(BankDTO);
                if (DeleteBank == null) return BadRequest("Could not add ");
                return Ok(DeleteBank);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("GetAll")]
        public async Task<IActionResult> Getall ()
        {
            try
            {
                var BankDTO
                    = new BankDTO();
                service = new BankService(mapper, config, messageLogger);
                var GetAllBank = await service.GetAll(BankDTO);
                if (GetAllBank == null) return BadRequest("Could not add ");
                return Ok(GetAllBank);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Getbyid")]
        public async Task<IActionResult> Getbackid([FromBody] BankDTO BankDTO)
        {
            try
            {
                service = new BankService(mapper, config, messageLogger);
                var getbackidBank = await service.getbyid(BankDTO);
                if (getbackidBank == null) return BadRequest("Could not add ");
                return Ok(getbackidBank);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Update")]
        public async Task<IActionResult> Update ([FromBody] BankDTO BankDTO)
        {
            try
            {
                service = new BankService(mapper, config, messageLogger);
                var updtaeBank = await service.Update(BankDTO);
                if (updtaeBank == null) return BadRequest("Could not add ");
                return Ok(updtaeBank);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("AddBanksp")]
        public async Task<IActionResult> AddBanksp ([FromBody] BankDTO BankDTO)
        {
            try
            {
                service = new BankService(mapper, config, messageLogger);
                var Addbank = await service.AddBanksp(BankDTO);
                if (Addbank == null) return BadRequest("Could not add ");
                return Ok(Addbank);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Deletesp")]
        public async Task<IActionResult> Deletesp ([FromBody] BankDTO BankDTO)
        {
            try
            {
                service = new BankService(mapper, config, messageLogger);
                var Deletebank = await service.Deletesp(BankDTO);
                if (Deletebank == null) return BadRequest("Could not add ");
                return Ok(Deletebank);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("getbyidsp")]
        public async Task<IActionResult> getbyidsp ([FromBody] BankDTO BankDTO)
        {
            try
            {
                service = new BankService(mapper, config, messageLogger);
                var getbyidBank = await service.getbyidsp(BankDTO);
                if (getbyidBank == null) return BadRequest("Could not add ");
                return Ok(getbyidBank);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Updatesp")]
        public async Task<IActionResult> Updatesp([FromBody] BankDTO BankDTO)
        {
            try
            {
                service = new BankService(mapper, config, messageLogger);
                var UpdatespBank = await service.Updatesp(BankDTO);
                if (UpdatespBank == null) return BadRequest("Could not add ");
                return Ok(UpdatespBank);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("GetAllsp")]
        public async Task<IActionResult> GetAllsp()
        {
            try
            {b 
                service = new BankService(mapper, config, messageLogger);
                var GetAllspBank = await service.GetAllsp();
                if (GetAllspBank == null) return BadRequest("Could not add ");
                return Ok(GetAllspBank);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}



