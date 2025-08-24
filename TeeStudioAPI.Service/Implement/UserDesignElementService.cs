using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TeeStudioAPI.Database.Context;
using TeeStudioAPI.Database.DTOs;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;
using TeeStudioAPI.Service.Interface;

namespace TeeStudioAPI.Service.Implement
{
    public class UserDesignElementService : IUserDesignElementService
    {
        private readonly EComDbContext _db;
        private readonly IMapper _mapper;

        public UserDesignElementService(EComDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<Result<UserDesignElement?>> GetUserDesignElementByIdAsync(long id)
        {
            var element = await _db.UserDesignElements.FirstOrDefaultAsync(x => x.Id == id && x.RecordStatus != 99);
            if (element == null)
                return new Result<UserDesignElement?> { Success = false, Message = "UserDesignElement not found." };
            return new Result<UserDesignElement?> { Success = true, Data = element };
        }

        public async Task<Result<List<UserDesignElement>>> GetUserDesignElementsByDesignIdAsync(long userDesignId)
        {
            var elements = await _db.UserDesignElements
                .Where(x => x.UserDesignId == userDesignId && x.RecordStatus != 99)
                .ToListAsync();
            return new Result<List<UserDesignElement>> { Success = true, Data = elements };
        }

        public async Task<Result<UserDesignElement>> SaveUserDesignElementAsync(UserDesignElementDto dto)
        {
            if (dto.Id.HasValue && dto.Id.Value > 0)
            {
                var result = await GetUserDesignElementByIdAsync(dto.Id.Value);
                if (result.Data == null)
                    return new Result<UserDesignElement> { Success = false, Message = "UserDesignElement not found." };

                var element = result.Data;
                element.ImageId = dto.ImageId;
                element.ScaleX = dto.ScaleX;
                element.ScaleY = dto.ScaleY;
                element.Content = dto.Content;
                element.FontSize = dto.FontSize;
                element.Color = dto.Color;
                element.FontFamily = dto.FontFamily;
                element.PositionX = dto.PositionX;
                element.PositionY = dto.PositionY;
                element.Rotation = dto.Rotation;
                element.IsText = dto.IsText;
                element.IsBack = dto.IsBack;
                element.ModifiedOn = DateTime.Now;

                _db.UserDesignElements.Update(element);
                await _db.SaveChangesAsync();
                return new Result<UserDesignElement> { Success = true, Data = element };
            }
            else
            {
                var element = _mapper.Map<UserDesignElement>(dto);
                _db.UserDesignElements.Add(element);
                await _db.SaveChangesAsync();
                return new Result<UserDesignElement> { Success = true, Data = element };
            }
        }

        public async Task<Result<bool>> DeleteUserDesignElementAsync(long id)
        {
            var element = await _db.UserDesignElements.FirstOrDefaultAsync(x => x.Id == id && x.RecordStatus != 99);
            if (element == null)
                return new Result<bool> { Success = false, Message = "UserDesignElement not found." };
            element.RecordStatus = 99;
            element.ModifiedOn = DateTime.Now;
            await _db.SaveChangesAsync();
            return new Result<bool> { Success = true, Data = true };
        }
    }
}