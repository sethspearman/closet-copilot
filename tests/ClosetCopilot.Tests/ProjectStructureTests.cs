namespace ClosetCopilot.Tests;

public sealed class ProjectStructureTests
{
    [Fact]
    public void WardrobeItem_RequiresCoreMvpFields()
    {
        var item = new ClosetCopilot.Core.Domain.Wardrobe.WardrobeItem
        {
            Id = 1,
            UserId = 42,
            Name = "Navy Oxford Shirt",
            Category = "Top",
            Subcategory = "ButtonDown",
            Color = "Navy",
            Season = "Fall",
            FormalityLevel = "SmartCasual",
        };

        Assert.Equal("Navy Oxford Shirt", item.Name);
        Assert.Equal("Top", item.Category);
    }
}
