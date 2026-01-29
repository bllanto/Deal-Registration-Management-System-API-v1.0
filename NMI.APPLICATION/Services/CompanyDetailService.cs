using NMI.DOMAIN.Contexts.Entities;
using NMI.DOMAIN.Contexts;
using NMI.APPLICATION.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace NMI.APPLICATION.Services
{
    public class CompanyDetailService : ICompanyDetail
    {
        private readonly DataContext _context;
        public CompanyDetailService(DataContext context) => this._context = context;

        public async Task<List<CompanyDetail>> AddCompanyDetail(CompanyDetail request)
        {
            _context.CompanyDetail.Add(request);
            await _context.SaveChangesAsync();

            return await _context.CompanyDetail.ToListAsync();
        }

        public async Task<List<CompanyDetail>?> DeleteCompanyDetail(int companyDetailId)
        {
            var company = await _context.CompanyDetail.FindAsync(companyDetailId);
            if (company is null)
                return null;

            _context.CompanyDetail.Remove(company);
            await _context.SaveChangesAsync();

            return await _context.CompanyDetail.ToListAsync();
        }

        public async Task<List<CompanyDetail>> GetAllCompanyDetails()
        {
            var response = await _context.CompanyDetail.ToListAsync();
            return response;
        }

        //public async Task<IEnumerable<CompanyDetail>> GetAllCompanyDetails()
        //{
        //    var response = await _context.CompanyDetail.ToListAsync();
        //    return response;
        //}


        public async Task<CompanyDetail?> GetCompanyDetailById(int companyDetailId)
        {
            var company = await _context.CompanyDetail.FindAsync(companyDetailId);
            if (company is null)
                return null;

            return company;
        }

        public async Task<List<CompanyDetail>?> UpdateCompanyDetail(int companyDetaildId, CompanyDetail request)
        {
            var company = await _context.CompanyDetail.FindAsync(companyDetaildId);
            if (company is null)
                return null;

            company.Name = request.Name;
            company.NoOfEmployees = request.NoOfEmployees;
            company.YearEstablish = request.YearEstablish;
            company.Specialization = request.Specialization;
   

            await _context.SaveChangesAsync();
            return await _context.CompanyDetail.ToListAsync();
        }
    }
}
