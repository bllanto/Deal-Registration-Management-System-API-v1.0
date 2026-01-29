using NMI.DOMAIN.Contexts.Entities;
using NMI.APPLICATION.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NMI.INFRASTRUCTURE.Controllers
{
    //[Authorize(Roles = "Admin,User")]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyDetailController : ControllerBase
    {
        private readonly ICompanyDetail _companyDetail;
        public CompanyDetailController(ICompanyDetail companyDetail) => _companyDetail = companyDetail;

        
        [HttpPost]
        [Route("AddCompanyDetail")]
        public async Task<ActionResult<List<CompanyDetail>>> AddCompanyDetail(CompanyDetail request)
        {
            var result = await _companyDetail.AddCompanyDetail(request);
            return Ok(result);
        }

        [HttpPut("{companyDetailId}")]
        public async Task<ActionResult<List<CompanyDetail>>> UpdateCompanyDetail(int companyDetailId, CompanyDetail request)
        {
            var result = await _companyDetail.UpdateCompanyDetail(companyDetailId, request);
            if (result is null)
                return NotFound("Company not found!");

            return Ok(result);
        }

        [HttpDelete("{companyDetailId}")]
        public async Task<ActionResult<List<CompanyDetail>>> DeleteCompanyDetail(int companyDetailId)
        {
            var result = await _companyDetail.DeleteCompanyDetail(companyDetailId);
            if (result is null)
                return NotFound("Company not found!");

            return Ok(result);
        }

        [HttpGet]
        [Route("GetCompanyDetails")]
        public async Task<ActionResult<List<CompanyDetail>>> GetAllCompanyDetails()
        {
            return Ok(await _companyDetail.GetAllCompanyDetails());
        }

        [HttpGet("{companyDetailId}")]
        public async Task<ActionResult<CompanyDetail>> GetCompanyDetailById(int companyDetailId)
        {
            var result = await _companyDetail.GetCompanyDetailById(companyDetailId);
            if (result is null)
                return NotFound("Company not found!");

            return Ok(result);
        }
    }
}
