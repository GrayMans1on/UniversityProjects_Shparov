using Inventory;
using NUnit.Framework;

namespace Inventory.Tests;

[TestFixture]
public class ItemStackAdditionalTests
{
    [Test]
    public void Constructor_SetsItemTypeAndCount()
    {
        ItemStack stack = new ItemStack(ItemType.Stone, 25);

        Assert.That(stack.ItemType, Is.EqualTo(ItemType.Stone));
        Assert.That(stack.Count, Is.EqualTo(25));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void Constructor_RejectsInvalidCount(int count)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ItemStack(ItemType.Stone, count));
    }

    [Test]
    public void Constructor_RejectsUnknownItemType()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ItemStack((ItemType)100, 10));
    }

    [Test]
    public void Add_CombinesStacksOfSameType()
    {
        ItemStack result = new ItemStack(ItemType.Stone, 25) + new ItemStack(ItemType.Stone, 40);

        Assert.That(result.ItemType, Is.EqualTo(ItemType.Stone));
        Assert.That(result.Count, Is.EqualTo(65));
    }

    [Test]
    public void Add_RejectsDifferentItemTypes()
    {
        Assert.Throws<InvalidOperationException>(() =>
        {
            ItemStack result = new ItemStack(ItemType.Stone, 25) + new ItemStack(ItemType.Torch, 40);
        });
    }

    [Test]
    public void Add_RejectsIntegerOverflow()
    {
        Assert.Throws<OverflowException>(() =>
        {
            ItemStack result = new ItemStack(ItemType.Stone, int.MaxValue) + new ItemStack(ItemType.Stone, 1);
        });
    }

    [Test]
    public void Subtract_DecreasesStackCount()
    {
        ItemStack result = new ItemStack(ItemType.Stone, 25) - 10;
        Assert.That(result.Count, Is.EqualTo(15));
    }

    [Test]
    public void Subtract_AnotherStackDecreasesCount()
    {
        ItemStack result = new ItemStack(ItemType.Stone, 25) - new ItemStack(ItemType.Stone, 10);
        Assert.That(result.Count, Is.EqualTo(15));
    }

    [Test]
    public void Subtract_RejectsDifferentItemTypes()
    {
        Assert.Throws<InvalidOperationException>(() =>
        {
            ItemStack result = new ItemStack(ItemType.Stone, 25) - new ItemStack(ItemType.Torch, 10);
        });
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(25)]
    [TestCase(30)]
    public void Subtract_RejectsInvalidAmount(int count)
    {
        Assert.Catch<Exception>(() =>
        {
            ItemStack result = new ItemStack(ItemType.Stone, 25) - count;
        });
    }

    [Test]
    public void Split_DistributesItemsEvenly()
    {
        List<ItemStack> result = new ItemStack(ItemType.Torch, 100).Split(4);
        Assert.That(result.Select(stack => stack.Count), Is.EqualTo(new[] { 25, 25, 25, 25 }));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(11)]
    public void Split_RejectsInvalidParts(int parts)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ItemStack(ItemType.Stone, 10).Split(parts));
    }

    [Test]
    public void SplitWithOverflow_SplitsStoneByMaximumSize()
    {
        List<ItemStack> result = new ItemStack(ItemType.Stone, 1200).SplitWithOverflow();
        Assert.That(result.Select(stack => stack.Count), Is.EqualTo(new[] { 999, 201 }));
    }

    [Test]
    public void SplitWithOverflow_SplitsTorchesByMaximumSize()
    {
        List<ItemStack> result = new ItemStack(ItemType.Torch, 200).SplitWithOverflow();
        Assert.That(result.Select(stack => stack.Count), Is.EqualTo(new[] { 99, 99, 2 }));
    }

    [Test]
    public void SplitWithOverflow_SplitsWoodByMaximumSize()
    {
        List<ItemStack> result = new ItemStack(ItemType.Wood, 1000).SplitWithOverflow();
        Assert.That(result.Select(stack => stack.Count), Is.EqualTo(new[] { 999, 1 }));
    }

    [Test]
    public void Equality_RequiresSameItemTypeAndCount()
    {
        ItemStack first = new ItemStack(ItemType.Stone, 25);
        ItemStack second = new ItemStack(ItemType.Stone, 25);
        ItemStack third = new ItemStack(ItemType.Torch, 25);
        ItemStack fourth = new ItemStack(ItemType.Stone, 40);

        Assert.That(first == second, Is.True);
        Assert.That(first != third, Is.True);
        Assert.That(first != fourth, Is.True);
    }

    [Test]
    public void ToString_ReturnsReadableStackName()
    {
        Assert.That(new ItemStack(ItemType.IronIngot, 8).ToString(), Is.EqualTo("Железный слиток x8"));
    }
}
