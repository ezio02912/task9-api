using Contract.Base;
using Contract.PicDomainAssignments;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.PicDomainAssignments;
using Volo.Abp.DependencyInjection;
using Domain.PicDomainAssignments;
using OfficeOpenXml;

namespace Application.PicDomainAssignments
{
    public class PicDomainAssignmentService : ServiceBase, IPicDomainAssignmentService,ITransientDependency
    {
        private readonly PicDomainAssignmentRepository _picDomainAssignmentRepository;

        public PicDomainAssignmentService(PicDomainAssignmentRepository picDomainAssignmentRepository)
        {
            _picDomainAssignmentRepository = picDomainAssignmentRepository;
        }
        
        public async Task<ResponseHttpBaseList<string>> GetPicListAsync(string picName)
        {
            var dataList = new ResponseHttpBaseList<string>();
            try
            {
                var picNames = await _picDomainAssignmentRepository.GetQueryable()
                    .WhereIf(!string.IsNullOrEmpty(picName), x => x.PicName.Contains(picName))
                    .Select(x => x.PicName)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToListAsync();
                dataList.Data = picNames;
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }

        public async Task<ResponseHttpBaseList<PicDomainAssignmentDto>> GetListAsync(PicDomainAssignmentFilter filter)
        {
            var dataList = new ResponseHttpBaseList<PicDomainAssignmentDto>();
            try
            {
                var query =  _picDomainAssignmentRepository.GetQueryable()
                    .WhereIf(!string.IsNullOrEmpty(filter.Domain), x => x.Domain.Contains(filter.Domain))
                    .WhereIf(!string.IsNullOrEmpty(filter.PicName), x => x.PicName.Contains(filter.PicName))
                    .WhereIf(filter.StartDate.HasValue, x => x.StartDate >= filter.StartDate.Value)
                    .WhereIf(filter.EndDate.HasValue, x => x.EndDate <= filter.EndDate.Value);
                   
                
                dataList.Total = await query.CountAsync();
                dataList.Data = await query
                    .OrderBy(x=>x.CreatedAt)
                    .Skip(filter.Skip)
                    .Take(filter.Take)
                    .Select(x => new PicDomainAssignmentDto
                    {
                        Id = x.Id,
                        Domain = x.Domain,
                        PicName = x.PicName,
                        StartDate = x.StartDate,
                        EndDate = x.EndDate,
                        CreatedAt = x.CreatedAt
                    })
                    .ToListAsync();
               
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }

        public async Task<ResponseHttpBaseBool> ImportExcelAsync(PicDomainAssignmentImportRequest req)
        {
            try
            {
                if(req.ExcelBytes == null)
                {
                    return new ResponseHttpBaseBool{
                        Status = false,
                        Message = "File is null"
                    };
                }
                using var stream = new MemoryStream(req.ExcelBytes);
                ExcelPackage.License.SetNonCommercialPersonal("NKai"); //This will also set the Company property to the organization name provided in the argument.

                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets[0];

                // Get PIC names from row 2
                var picNames = new List<string>();
                int col = 1;
                while (true)
                {
                    var picName = worksheet.Cells[2, col].Value?.ToString();
                    if (string.IsNullOrEmpty(picName))
                        break;
                    picNames.Add(picName.Trim().ToUpper());
                    col++;
                }

                // Read domains for each PIC by column
                var assignments = new List<PicDomainAssignment>();
                var domainSet = new HashSet<string>(); // To track all domains across all PICs
                
                for (int picIndex = 0; picIndex < picNames.Count; picIndex++)
                {
                    int row = 3;
                    var picDomains = new HashSet<string>(); // To track domains for current PIC
                    
                    while (true)
                    {
                        var domain = worksheet.Cells[row, picIndex + 1].Value?.ToString();
                        if (string.IsNullOrEmpty(domain))
                            break;

                        // Check if domain is already assigned to this PIC (duplicate in same column)
                        if (picDomains.Contains(domain))
                        {
                            return new ResponseHttpBaseBool
                            {
                                Status = false,
                                Message = $"Domain '{domain}' bị trùng trong cột của PIC '{picNames[picIndex]}'. Vui lòng kiểm tra lại file Excel."
                            };
                        }

                        // Check if domain is already assigned to another PIC
                        if (domainSet.Contains(domain))
                        {
                            return new ResponseHttpBaseBool
                            {
                                Status = false,
                                Message = $"Domain '{domain}' đã được gán cho PIC khác. Vui lòng kiểm tra lại file Excel."
                            };
                        }

                        assignments.Add(new PicDomainAssignment
                        {
                            Domain = domain,
                            PicName = picNames[picIndex],
                            StartDate = req.StartDate ?? DateTime.UtcNow,
                            EndDate = req.EndDate,
                            CreatedAt = DateTime.UtcNow
                        });

                        picDomains.Add(domain);
                        domainSet.Add(domain);
                        row++;
                    }
                }
                
                // Save to database
                await _picDomainAssignmentRepository.AddRangeAsync(assignments);
                return new ResponseHttpBaseBool{
                    Status = true,
                    Message = "Imported successfully"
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