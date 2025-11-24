Item bigBox = new BoxItem("Большая коробка->");
Item mediumBox = new BoxItem("Средняя коробка->");
Item smallBox = new BoxItem("Маленькая коробка->");

bigBox.Add(mediumBox);
bigBox.Add(smallBox);

Item phone = new ProductItem("iPhone");
Item laptop = new ProductItem("MacBook");
mediumBox.Add(phone);
mediumBox.Add(laptop);

Item headphones = new ProductItem("AirPods");
Item charger = new ProductItem("Зарядка");
smallBox.Add(headphones);
smallBox.Add(charger);

bigBox.Display();
Console.WriteLine();

bigBox.Remove(mediumBox);
bigBox.Display();

abstract class Item
{
    protected string ItemName;
    protected string OwnerName;
    protected Item(string name) => ItemName = name;
    public void SetOwner(string o) => OwnerName = o;
    public virtual void Add(Item subItem) { }
    public virtual void Remove(Item subItem) { }
    public abstract void Display();
}

class ProductItem : Item
{
    public ProductItem(string name) : base(name) { }

    public override void Add(Item subItem)
    {
        throw new Exception("Нельзя добавить в продукт");
    }

    public override void Display()
    {
        Console.WriteLine(ItemName);
    }

    public override void Remove(Item subItem)
    {
        throw new Exception("Нельзя удалить из продукта");
    }
}

class BoxItem : Item
{
    private List<Item> children;

    public BoxItem(string name) : base(name)
    {
        children = new List<Item>();
    }

    public override void Display()
    {
        foreach (Item item in children)
        {
            if (OwnerName != null)
                Console.Write(OwnerName);
            item.Display();
        }
    }

    public override void Remove(Item subItem) => children.Remove(subItem);

    public override void Add(Item subItem)
    {
        subItem.SetOwner(this.ItemName);
        children.Add(subItem);
    }
}