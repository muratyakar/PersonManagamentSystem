using DocumentGroupService.Data;
using DocumentGroupService.Entities;
using DocumentGroupService.Models;
using DocumentGroupService.Services.Interfaces;
using DocumentGroupService.Utils;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DocumentGroupService.Services
{
    public class DocumentGroupsService : IDocumentGroupService
    {
        private readonly DocumentGroupDbContext _context;
        private readonly IValidator<DocumentGroupRequest> _validator;

        public DocumentGroupsService(DocumentGroupDbContext context, IValidator<DocumentGroupRequest> validator)
        {
            _context = context;
            _validator = validator;
        }

        public async Task AddAsync(DocumentGroupRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            if (!StringHelper.IsValidLength(request.GroupName, 100))
                throw new ArgumentException("GroupName is too long.");

            var groupName = StringHelper.TrimOrNull(request.GroupName);

            var entity = new DocumentGroup
            {
                GroupName = request.GroupName,
                Order = request.Order,
                Locked = false,
                Deleted = false,
                CreatedAt = DateTime.Now,
            };

            await _context.DocumentGroups.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.DocumentGroups.FindAsync(id);
            if (entity == null || entity.Deleted) return;

            entity.Deleted = true;
            entity.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }

        public async Task<List<DocumentGroupResponse>> GetAllAsync()
        {
            return await _context.DocumentGroups
                .Where(d => !d.Deleted)
                .Select(d => new DocumentGroupResponse
                {
                    Id = d.Id,
                    GroupName = d.GroupName,
                    Order = d.Order,
                    Locked = d.Locked,
                    Deleted = d.Deleted,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt
                }).ToListAsync();
        }

        public async Task<DocumentGroupResponse?> GetByIdAsync(int id)
        {
            var entity = await _context.DocumentGroups.FindAsync(id);
            if (entity == null || entity.Deleted) return null;

            return new DocumentGroupResponse
            {
                Id = entity.Id,
                GroupName = entity.GroupName,
                Order = entity.Order,
                Locked = entity.Locked,
                Deleted = entity.Deleted,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public async Task UpdateAsync(int id, DocumentGroupRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var entity = await _context.DocumentGroups.FindAsync(id);
            if (entity == null || entity.Deleted) return;

            if (!StringHelper.IsValidLength(request.GroupName, 100))
                throw new ArgumentException("GroupName is too long.");

            entity.GroupName = request.GroupName;
            entity.Order = request.Order;
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }
}
