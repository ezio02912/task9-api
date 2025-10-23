using Contract.Countrys;

namespace Contract.CountryServices
{
    public interface ICountryService
    {
        Task<CountryDto> CreateAsync(CreateUpdateCountryDto input);
        Task<CountryDto> UpdateAsync(CreateUpdateCountryDto input,int id);
        Task DeleteAsync(int id);
        Task<List<CountryDto>> GetListAsync();
        

    }
}