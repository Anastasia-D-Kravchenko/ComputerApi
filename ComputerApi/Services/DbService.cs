using ComputerApi.Data;
using ComputerApi.DTOs;
using ComputerApi.Entities;
using ComputerApi.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ComputerApi.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _dbContext;

    public DbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<PcListDto>> GetAllPcsAsync()
    {
        return await _dbContext.PCs
            .Select(p => new PcListDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            })
            .ToListAsync();
    }

    public async Task<PcWithComponentsDto> GetPcWithComponentsByIdAsync(int id)
    {
        var result = await _dbContext.PCs
            .Where(p => p.Id == id)
            .Select(p => new PcWithComponentsDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock,
                Components = p.PCComponents.Select(pcc => new PcComponentDto
                {
                    Amount = pcc.Amount,
                    Component = new ComponentDto
                    {
                        Code = pcc.Component.Code,
                        Name = pcc.Component.Name,
                        Description = pcc.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pcc.Component.Manufacturer.Id,
                            Abbreviation = pcc.Component.Manufacturer.Abbreviation,
                            FullName = pcc.Component.Manufacturer.FullName,
                            FoundationDate = pcc.Component.Manufacturer.FoundationDate
                        },
                        Type = new ComponentTypeDto
                        {
                            Id = pcc.Component.ComponentType.Id,
                            Abbreviation = pcc.Component.ComponentType.Abbreviation,
                            Name = pcc.Component.ComponentType.Name
                        }
                    }
                })
            })
            .FirstOrDefaultAsync();

        if (result == null)
        {
            throw new NotFoundException($"PC with id={id} was not found.");
        }

        return result;
    }

    public async Task<PcListDto> AddPcAsync(CreatePcDto dto)
    {
        var pc = new PC
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        await _dbContext.PCs.AddAsync(pc);
        await _dbContext.SaveChangesAsync();

        return new PcListDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task UpdatePcAsync(int id, UpdatePcDto dto)
    {
        var pc = await _dbContext.PCs.FirstOrDefaultAsync(p => p.Id == id);

        if (pc == null)
        {
            throw new NotFoundException($"PC with id={id} was not found.");
        }

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _dbContext.SaveChangesAsync();
    }

    public async Task RemovePcByIdAsync(int id)
    {
        var pc = await _dbContext.PCs.FirstOrDefaultAsync(p => p.Id == id);

        if (pc == null)
        {
            throw new NotFoundException($"PC with id={id} was not found.");
        }

        _dbContext.PCs.Remove(pc);
        await _dbContext.SaveChangesAsync();
    }
}
