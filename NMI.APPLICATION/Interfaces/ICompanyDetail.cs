using NMI.DOMAIN.Contexts.Entities;

namespace NMI.APPLICATION.Interfaces
{
    public interface ICompanyDetail
    {
        Task<List<CompanyDetail>> GetAllCompanyDetails();
        //Task<IEnumerable<CompanyDetail>> GetAllCompanyDetails();
        Task<CompanyDetail?> GetCompanyDetailById(int companyDetailId);
        Task<List<CompanyDetail>> AddCompanyDetail(CompanyDetail request);
        Task<List<CompanyDetail>?> UpdateCompanyDetail(int companyDetailId, CompanyDetail request);
        Task<List<CompanyDetail>?> DeleteCompanyDetail(int companyDetailId);
    }
}
