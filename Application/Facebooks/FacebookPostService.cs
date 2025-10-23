using Contract;
using Contract.Base;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository;
using Volo.Abp.DependencyInjection;
using Domain.Facebooks;
using OfficeOpenXml;

namespace Application
{
    public interface IFacebookCommentService
    {
        Task<ApiResponseBase<FacebookCommentDto>> CreateAsync(FacebookCommentDto facebookCommentDto);
        Task<ApiResponseBase<bool>> CreateListAsync(List<FacebookCommentDto> facebookCommentDto);
        Task<ApiResponseBase<List<FacebookCommentDto>>>  GetListAsync(BaseFilterPagingDto? filter);
    }

    public class FacebookCommentService : ServiceBase, IFacebookCommentService,ITransientDependency
    {
        private readonly FacebookCommentRepository _facebookCommentRepository;

        public FacebookCommentService(FacebookCommentRepository facebookCommentRepository) => 
        (_facebookCommentRepository) = (facebookCommentRepository);
        
        public async Task<ApiResponseBase<FacebookCommentDto>> CreateAsync(FacebookCommentDto facebookCommentDto)
        {
            var dataList = new ApiResponseBase<FacebookCommentDto>();
            try
            {

                var facebookComment = new FacebookComment
                {
                    CommenterName = facebookCommentDto.ProfileName,
                    FacebookUrl = facebookCommentDto.InputUrl,
                    Comment = facebookCommentDto.Comment,
                    ProfileUrl = facebookCommentDto.ProfileUrl,
                    ProfilePicture = facebookCommentDto.ProfilePicture,
                    ProfileId = facebookCommentDto.ProfileId,
                    ProfileName = facebookCommentDto.ProfileName,
                    FacebookId = facebookCommentDto.FacebookId,
                    PostTitle = facebookCommentDto.PostTitle,
                    GroupTitle = facebookCommentDto.GroupTitle,
                    InputUrl = facebookCommentDto.InputUrl,
                    CreatedAt = DateTime.UtcNow
                };

                await _facebookCommentRepository.InsertAsync(facebookComment);
                dataList.Data = facebookCommentDto;
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }
        public async Task<ApiResponseBase<bool>> CreateListAsync(List<FacebookCommentDto> facebookCommentDtos)
        {
            var dataList = new ApiResponseBase<bool>();
            try
            {
                var facebookComments = new List<FacebookComment>();
                foreach (var facebookCommentDto in facebookCommentDtos)
                {
                    facebookComments.Add(new FacebookComment
                    {
                        CommenterName = facebookCommentDto.ProfileName,
                        FacebookUrl = facebookCommentDto.InputUrl,
                        Comment = facebookCommentDto.Comment,
                        ProfileUrl = facebookCommentDto.ProfileUrl,
                        ProfilePicture = facebookCommentDto.ProfilePicture,
                        ProfileId = facebookCommentDto.ProfileId,
                        ProfileName = facebookCommentDto.ProfileName,
                        FacebookId = facebookCommentDto.FacebookId,
                        PostTitle = facebookCommentDto.PostTitle,
                        GroupTitle = facebookCommentDto.GroupTitle,
                        InputUrl = facebookCommentDto.InputUrl,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                await _facebookCommentRepository.AddRangeAsync(facebookComments);
                dataList.Data = true;
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }
        public async Task<ApiResponseBase<List<FacebookCommentDto>>> GetListAsync(BaseFilterPagingDto? filter)
        {
            var dataList = new ApiResponseBase<List<FacebookCommentDto>>();
            try
            {
                var query = _facebookCommentRepository.GetQueryable().Where(x => 
                string.IsNullOrEmpty(filter.FilterText) ? true : 
                (x.ProfileName!.Contains(filter.FilterText) 
                || x.InputUrl!.Contains(filter.FilterText)
                || x.Comment!.Contains(filter.FilterText)
                || x.GroupTitle!.Contains(filter.FilterText)
                || x.PostTitle!.Contains(filter.FilterText)
                || x.FacebookId!.Contains(filter.FilterText)
                || x.ProfileId!.Contains(filter.FilterText)
                || x.ProfilePicture!.Contains(filter.FilterText))
                );

                if(filter.FromDate != null)
                {
                    query = query.Where(x => x.CreatedAt >= filter.FromDate);
                }
                if(filter.ToDate != null)
                {
                    query = query.Where(x => x.CreatedAt <= filter.ToDate);
                }
                dataList.TotalItems  = await query.CountAsync();
                query = query.OrderByDescending(x => x.CreatedAt);
                dataList.Data = await query.Select(x => new FacebookCommentDto
                {
                    Id = x.Id,
                    Comment = x.Comment,
                    ProfileUrl = x.ProfileUrl,
                    ProfilePicture = x.ProfilePicture,
                    ProfileId = x.ProfileId,
                    ProfileName = x.ProfileName,
                    FacebookId = x.FacebookId,
                    PostTitle = x.PostTitle,
                    GroupTitle = x.GroupTitle,
                    InputUrl = x.InputUrl,
                    CreatedAt = x.CreatedAt
                }).Skip(filter.Skip).Take(filter.Take).ToListAsync();
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }


         public async Task<ResponseHttpBase<byte[]>> ExportExcelAsync(BaseFilterPagingDto filter)
        {
            var response = new ResponseHttpBase<byte[]>();
            try
            {
                var data = new List<FacebookCommentDto>();

                try
                {
                    var query = _facebookCommentRepository.GetQueryable().Where(x => 
                    string.IsNullOrEmpty(filter.FilterText) ? true : 
                    (x.ProfileName!.Contains(filter.FilterText) 
                    || x.InputUrl!.Contains(filter.FilterText)
                    || x.Comment!.Contains(filter.FilterText)
                    || x.GroupTitle!.Contains(filter.FilterText)
                    || x.PostTitle!.Contains(filter.FilterText)
                    || x.FacebookId!.Contains(filter.FilterText)
                    || x.ProfileId!.Contains(filter.FilterText)
                    || x.ProfilePicture!.Contains(filter.FilterText))
                    );
                    if(filter.FromDate != null)
                    {
                        query = query.Where(x => x.CreatedAt >= filter.FromDate);
                    }
                    if(filter.ToDate != null)
                    {
                        query = query.Where(x => x.CreatedAt <= filter.ToDate);
                    }

                    query = query.OrderByDescending(x => x.CreatedAt);
                    data = await query.Select(x => new FacebookCommentDto
                    {
                        Id = x.Id,
                        Comment = x.Comment,
                        ProfileUrl = x.ProfileUrl,
                        ProfilePicture = x.ProfilePicture,
                        ProfileId = x.ProfileId,
                        ProfileName = x.ProfileName,
                        FacebookId = x.FacebookId,
                        PostTitle = x.PostTitle,
                        GroupTitle = x.GroupTitle,
                        InputUrl = x.InputUrl,
                        CreatedAt = x.CreatedAt
                    }).ToListAsync();
                }
                catch (Exception ex)
                {
                    response.Message = ex.Message;
                    response.Status = false;
                    return response;
                }


                ExcelPackage.License.SetNonCommercialPersonal("NKai");
                var excel = new ExcelPackage();
                var worksheet = excel.Workbook.Worksheets.Add($"Facebook Comment {filter.ToDate.ToString("MM/yyyy")}");
                int currentRow = 1;
             
                worksheet.Cells[currentRow, 1].Value = "Thông tin người dùng";
                worksheet.Cells[currentRow, 2].Value = "Tiêu đề Nhóm/Trang";
                worksheet.Cells[currentRow, 3].Value = "Tiêu đề bài viết";
                worksheet.Cells[currentRow, 4].Value = "Nội dung bình luận";
                worksheet.Cells[currentRow, 5].Value = "Ngày tạo";
                currentRow++;
                for (int i = 0; i < data.Count; i++)
                {
                    worksheet.Cells[currentRow, 1].Value = data[i].ProfileName; 
                    
                    if (!string.IsNullOrEmpty(data[i].ProfileUrl) && Uri.IsWellFormedUriString(data[i].ProfileUrl, UriKind.Absolute))
                    {
                        worksheet.Cells[currentRow, 1].Hyperlink = new Uri(data[i].ProfileUrl);
                    }
                    
                    worksheet.Cells[currentRow, 2].Value = data[i].GroupTitle; 
                    worksheet.Cells[currentRow, 3].Value = data[i].PostTitle;
                    
                    if (!string.IsNullOrEmpty(data[i].InputUrl) && Uri.IsWellFormedUriString(data[i].InputUrl, UriKind.Absolute))
                    {
                        worksheet.Cells[currentRow, 3].Hyperlink = new Uri(data[i].InputUrl);
                    }
                    
                    worksheet.Cells[currentRow, 4].Value = data[i].Comment;
                    worksheet.Cells[currentRow, 5].Value = data[i].CreatedAt.ToString("dd/MM/yyyy");
                    currentRow++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                response.Data = excel.GetAsByteArray();
                response.Status = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }
    }
}