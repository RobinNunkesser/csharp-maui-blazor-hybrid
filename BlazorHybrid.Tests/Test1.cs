using BlazorHybrid.Services;

namespace BlazorHybrid.Tests;

[TestClass]
public class TodoServiceTests
{
    [TestMethod]
    public void Items_IsEmptyByDefault()
    {
        var service = new TodoService();
        Assert.IsEmpty(service.Items);
    }

    [TestMethod]
    public void Add_AddsItem()
    {
        var service = new TodoService();
        service.Add("Buy milk");
        Assert.HasCount(1, service.Items);
        Assert.AreEqual("Buy milk", service.Items[0].Title);
    }

    [TestMethod]
    public void Add_TrimsTitle()
    {
        var service = new TodoService();
        service.Add("  Buy milk  ");
        Assert.AreEqual("Buy milk", service.Items[0].Title);
    }

    [TestMethod]
    public void Add_EmptyTitle_DoesNotAdd()
    {
        var service = new TodoService();
        service.Add("   ");
        Assert.IsEmpty(service.Items);
    }

    [TestMethod]
    public void Toggle_ChangesIsDone()
    {
        var service = new TodoService();
        service.Add("Buy milk");
        var item = service.Items[0];
        service.Toggle(item);
        Assert.IsTrue(item.IsDone);
        service.Toggle(item);
        Assert.IsFalse(item.IsDone);
    }

    [TestMethod]
    public void PendingCount_ReflectsUndoneItems()
    {
        var service = new TodoService();
        service.Add("A");
        service.Add("B");
        service.Toggle(service.Items[0]);
        Assert.AreEqual(1, service.PendingCount);
    }
}

