using Contract.Base;
using Contract.GroupKeywords;
using Domain.GroupKeywords;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SqlServ4r.Repository.GroupKeywords;
using SqlServ4r.Repository.Groups;
using Volo.Abp.DependencyInjection;

namespace Application.GroupKeywords
{
    public class GroupKeywordService : ServiceBase, IGroupKeywordService,ITransientDependency
    {
        private readonly GroupKeywordRepository _groupKeywordRepository;
        private readonly GroupRepository _groupRepository;
        public GroupKeywordService(GroupKeywordRepository groupKeywordRepository, GroupRepository groupRepository) => 
        (_groupKeywordRepository, _groupRepository) = (groupKeywordRepository, groupRepository);
        
        public async Task<ResponseHttpBaseList<GroupKeywordDto>> GetListAsync(int groupId = 0)
        {
            var dataList = new ResponseHttpBaseList<GroupKeywordDto>();
            try
            {
                var query = _groupKeywordRepository.GetQueryable().WhereIf(groupId > 0, x => x.GroupId == groupId);
                dataList.Data = await query.Select(x => new GroupKeywordDto
                {
                    Id = x.Id,
                    GroupName = x.GroupName,
                    Keyword = x.Keyword,
                    GroupId = x.GroupId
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
                var groups = await _groupRepository.GetListAsync(null);
                var groupKeywordEntities = await _groupKeywordRepository.GetListAsync(null);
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
                var groupKeywords = new List<GroupKeyword>();
                
                //main logic import file 
                int row = 2; // Start from row 2
                var endRow = worksheet.Dimension.End.Row;

                while (row <= endRow)
                {
                    DateTime dateValue;
                    var groupName = worksheet.Cells[row, 1].Value?.ToString() ?? string.Empty;
                    var keyword = worksheet.Cells[row, 2].Value?.ToString() ?? string.Empty;
                    var groupId = groups.FirstOrDefault(x => x.Name == groupName)?.Id ?? 0;
                    if (string.IsNullOrEmpty(groupName) || 
                        string.IsNullOrEmpty(keyword) )
                    {
                        throw new Exception("Dữ liệu không hợp lệ tại dòng " + row);
                    }
                    if (groupId == 0)
                    {
                        throw new Exception("Tên group không tồn tại trong hệ thống tại dòng " + row);
                    }

                    if (groupKeywordEntities.Any(x => x.GroupName == groupName && x.Keyword == keyword) 
                        || groupKeywords.Any(x => x.GroupName == groupName && x.Keyword == keyword)
                    )
                    {
                        row++;
                        continue;
                    }

                    groupKeywords.Add(new GroupKeyword
                    {
                        GroupName = groupName,
                        Keyword = keyword,
                        GroupId = groupId,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now,
                    });
                    row++;
                }

                await _groupKeywordRepository.AddRangeAsync(groupKeywords);
                return new ResponseHttpBaseBool{
                    Status = true,
                    Message = $"Import thành công {groupKeywords.Count} dòng"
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