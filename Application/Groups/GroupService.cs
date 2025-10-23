using Contract.Base;
using Contract.Groups;
using Domain.Groups;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SqlServ4r.Repository.Brands;
using SqlServ4r.Repository.Groups;
using Volo.Abp.DependencyInjection;

namespace Application.Groups
{
    public class GroupService : ServiceBase, IGroupService,ITransientDependency
    {
        private readonly GroupRepository _groupRepository;
        private readonly BrandRepository _brandRepository;

        public GroupService(GroupRepository groupRepository, BrandRepository brandRepository) => 
        (_groupRepository, _brandRepository) = (groupRepository, brandRepository);
        
        public async Task<ResponseHttpBaseList<GroupDto>> GetListAsync(int brandId = 0)
        {
            var dataList = new ResponseHttpBaseList<GroupDto>();
            try
            {
                var query = _groupRepository.GetQueryable().WhereIf(brandId > 0, x => x.BrandId == brandId);
                dataList.Data = await query.Select(x => new GroupDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    BrandId = x.BrandId
                }).ToListAsync();
                dataList.Total = dataList.Data.Count;
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }

        public async Task<ResponseHttpBaseBool> ImportExcelAsync(ImportRequestBase req)
        {
            try
            {
                var brands = await _brandRepository.GetListAsync(null);
                var groupEntities = await _groupRepository.GetListAsync(null);
                using var stream = new MemoryStream(req.ExcelBytes);
                ExcelPackage.License.SetNonCommercialPersonal("NKai"); 
                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets["Rawdata"];
                if (worksheet == null)
                {
                    return new ResponseHttpBaseBool
                    {
                        Status = false,
                        Message = "Không tìm thấy sheet Rawdata trong file Excel"
                    };
                }

                // Get raw data from col C
                var groups = new List<Group>();
                
                //main logic import file 
                int row = 2; // Start from row 2
                var endRow = worksheet.Dimension.End.Row;

                while (row <= endRow)
                {
                    DateTime dateValue;

                    var group = worksheet.Cells[row, 1].Value?.ToString() ?? string.Empty;
                    var brand = worksheet.Cells[row, 2].Value?.ToString() ?? string.Empty;
                    var brandId = brands.FirstOrDefault(x => x.Name == brand)?.Id ?? 0;
                    if (string.IsNullOrEmpty(group) || 
                        string.IsNullOrEmpty(brand) ||
                        brandId == 0)
                    {
                        throw new Exception("Dữ liệu không hợp lệ tại dòng " + row);
                    }

                    if (groupEntities.Any(x => x.Name == group && x.BrandId == brandId) 
                        || groups.Any(x => x.Name == group && x.BrandId == brandId)
                    )
                    {
                        row++;
                        continue;
                    }

                    groups.Add(new Group
                    {
                        Name = group,
                        BrandId = brandId,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now,
                    });
                    row++;
                }

                await _groupRepository.AddRangeAsync(groups);
                return new ResponseHttpBaseBool{
                    Status = true,
                    Message = $"Import thành công {groups.Count} dòng"
                };
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return new ResponseHttpBaseBool{
                    Status = false,
                    Message = ex.Message
                };
            }
        }
    }
}