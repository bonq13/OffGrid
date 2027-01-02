using OffGrid.Domain.Entities;
using OffGrid.Domain.Enums;
using OffGrid.Infrastructure.Persistence.Repositories;

namespace OffGrid.Infrastructure.Tests;

public class BackpackRepositoryTests : IClassFixture<PostgresFixture>
{
    private static readonly DateOnly Today = new(2026, 12, 12);
    private readonly PostgresFixture _fixture;
    
    public BackpackRepositoryTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetByIdAsync_SavedBackapckWithItems_ReturnsBackpackWithItems()
    {
        //Arrange
        var backpack = new Backpack("Bieszczady", 40.0, 1500.0);
        backpack.Add(new GearItem("Mora Companion", 200.0, ItemCategory.CuttingTool, Today));

        await using (var writeContext = _fixture.CreateContext())
        {
            var writeRepository = new BackpackRepository(writeContext);
            writeRepository.Add(backpack);
            await writeContext.SaveChangesAsync();
        }
        
        //Act
        await using var readContext = _fixture.CreateContext();
        var loaded = await new BackpackRepository(readContext).GetByIdAsync(backpack.Id);
        
        //Assert
        Assert.NotNull(loaded);
        Assert.Single(loaded.Items);
        Assert.Equal(1700.0, loaded.TotalWeightGrams);
    }

    [Fact]
    public async Task Remove_BackpackWithItems_KeepsItems()
    {
        //Arrange 
        var backpack = new Backpack("Bieszczady", 40.0, 1500.0);
        var item = new GearItem("Mora Companion", 200.0, ItemCategory.CuttingTool, Today);
        backpack.Add(item);
        
        await using (var writeContext = _fixture.CreateContext())
        {
            var writeRepository = new BackpackRepository(writeContext);
            writeRepository.Add(backpack);
            await writeContext.SaveChangesAsync();
        }
        
        //Act
        await using (var deleteContext = _fixture.CreateContext())
        {
            var deleteRepository = new BackpackRepository(deleteContext);
            var toDelete = await deleteRepository.GetByIdAsync(backpack.Id);
            Assert.NotNull(toDelete);
            deleteRepository.Remove(toDelete);
            await deleteContext.SaveChangesAsync();
        }
        
        //Assert
        await using var readContext = _fixture.CreateContext();
        var deletedBackpack = await new BackpackRepository(readContext).GetByIdAsync(backpack.Id);
        var keptKnife = await new ItemRepository(readContext).GetByIdAsync(item.Id);
        
        Assert.Null(deletedBackpack);
        Assert.NotNull(keptKnife);
    }
}