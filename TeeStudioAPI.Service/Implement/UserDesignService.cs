using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TeeStudioAPI.Database.Context;
using TeeStudioAPI.Database.DTOs;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;
using TeeStudioAPI.Service.Interface;

namespace TeeStudioAPI.Service.Implement
{
    public class UserDesignService : IUserDesignService
    {
        private readonly EComDbContext _db;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly ExtensionService _extensionService;

        public UserDesignService(EComDbContext db, IMapper mapper, IConfiguration config, ExtensionService extensionService)
        {
            _db = db;
            _mapper = mapper;
            _config = config;
            _extensionService = extensionService;
        }

        public async Task<Result<UserDesign?>> GetUserDesignByIdAsync(long id)
        {
            var design = await _db.UserDesigns.FirstOrDefaultAsync(x => x.Id == id && x.RecordStatus != 99);
            if (design == null)
                return new Result<UserDesign?> { Success = false, Message = "UserDesign not found." };

            return new Result<UserDesign?> { Success = true, Data = design };
        }

        public async Task<Result<List<UserDesign>>> GetUserDesignsByUserIdAsync(long userId)
        {
            var designs = await _db.UserDesigns.Where(x => x.UserId == userId && x.RecordStatus != 99).ToListAsync();
            return new Result<List<UserDesign>> { Success = true, Data = designs };
        }

        public async Task<Result<UserDesign>> SaveUserDesignAsync(UserDesignDto dto, HttpRequest Request)
        {
            // Handle file upload (if any)
            var fileFrontName = "";
            byte[] imageFrontBytes = null;
            var fileBackName = "";
            byte[] imageBackBytes = null;
            var pathSave = _config["FolderSave:UserDesign"];

            if (dto.DesignFrontFile != null && dto.DesignFrontFile.Length > 0)
            {
                fileFrontName = $"UserId_{dto.UserId}/{Guid.NewGuid()}_{dto.DesignFrontFile.FileName}";

                using (var ms = new MemoryStream())
                {
                    await dto.DesignFrontFile.CopyToAsync(ms);
                    imageFrontBytes = ms.ToArray();
                }
            }
            if (dto.DesignBackFile != null && dto.DesignBackFile.Length > 0)
            {
                fileBackName = $"UserId_{dto.UserId}/{Guid.NewGuid()}_{dto.DesignBackFile.FileName}";

                using (var ms = new MemoryStream())
                {
                    await dto.DesignBackFile.CopyToAsync(ms);
                    imageBackBytes = ms.ToArray();
                }
            }
            if (dto.Id.HasValue && dto.Id.Value > 0)
            {
                var result = await GetUserDesignByIdAsync(dto.Id.Value);
                if (result.Data == null)
                    return new Result<UserDesign> { Success = false, Message = "UserDesign not found." };

                var design = result.Data;
                design.ProductVarianId = dto.ProductVarianId;
                design.DesignName = dto.DesignName;
                design.DesignFrontUrl = dto.DesignFrontUrl;
                design.DesignBackUrl = dto.DesignBackUrl;
                design.IsPublic = dto.IsPublic;
                design.ModifiedOn = DateTime.Now;

                if (!string.IsNullOrEmpty(fileFrontName) && imageFrontBytes != null
                        && !string.IsNullOrEmpty(design.DesignFrontUrl)
                        && design.DesignFrontUrl.Split('/').Last().ToString() == dto.DesignFrontFile.FileName)
                {
                    var resultSave = await _extensionService.SaveFile(fileFrontName, imageFrontBytes, pathSave);
                    if (resultSave.Success)
                    {
                        design.DesignFrontUrl = $"{Request.Scheme}://{Request.Host}{resultSave.Data}";
                    }
                    else
                    {
                        return new Result<UserDesign> { Success = false, Message = resultSave.Message ?? "Failed to update image for UserDesign." };
                    }
                }
                if (!string.IsNullOrEmpty(fileBackName) && imageBackBytes != null
                        && !string.IsNullOrEmpty(design.DesignBackUrl)
                        && design.DesignBackUrl.Split('/').Last().ToString() == dto.DesignBackFile.FileName)
                {
                    var resultSave = await _extensionService.SaveFile(fileBackName, imageBackBytes, pathSave);
                    if (resultSave.Success)
                    {
                        design.DesignBackUrl = $"{Request.Scheme}://{Request.Host}{resultSave.Data}";
                    }
                    else
                    {
                        return new Result<UserDesign> { Success = false, Message = resultSave.Message ?? "Failed to update image for UserDesign." };
                    }
                }

                _db.UserDesigns.Update(design);
                await _db.SaveChangesAsync();
                return new Result<UserDesign> { Success = true, Data = design };
            }
            else
            {
                var design = _mapper.Map<UserDesign>(dto);

                if (imageFrontBytes != null)
                {
                    var resultSave = await _extensionService.SaveFile(fileFrontName, imageFrontBytes, pathSave);
                    if (resultSave.Success)
                    {
                        design.DesignFrontUrl = $"{Request.Scheme}://{Request.Host}{resultSave.Data}";
                    }
                    else
                    {
                        return new Result<UserDesign> { Success = false, Message = resultSave.Message ?? "Failed to save image for UserDesign." };
                    }
                }
                if (imageBackBytes != null)
                {
                    var resultSave = await _extensionService.SaveFile(fileBackName, imageBackBytes, pathSave);
                    if (resultSave.Success)
                    {
                        design.DesignBackUrl = $"{Request.Scheme}://{Request.Host}{resultSave.Data}";
                    }
                    else
                    {
                        return new Result<UserDesign> { Success = false, Message = resultSave.Message ?? "Failed to save image for UserDesign." };
                    }
                }

                _db.UserDesigns.Add(design);
                await _db.SaveChangesAsync();
                return new Result<UserDesign> { Success = true, Data = design };
            }
        }

        public async Task<Result<bool>> DeleteUserDesignAsync(long id, int userId)
        {
            var design = await _db.UserDesigns.FirstOrDefaultAsync(x => x.Id == id && x.RecordStatus != 99);
            if (design == null)
                return new Result<bool> { Success = false, Message = "UserDesign not found." };
            if (design.UserId == userId)
                return new Result<bool> { Success = false, Message = "User have not permission." };
            design.RecordStatus = 99;
            design.ModifiedOn = DateTime.Now;
            await _db.SaveChangesAsync();
            return new Result<bool> { Success = true, Data = true };
        }
    }
}