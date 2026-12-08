
using Clean_arch.Domain.Shared;

public class OrderDto
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public int TotalItems { get; set; }
    public long TotalPrice { get; set; }
    public bool IsFinally { get; set; }

    public List<OrderItemDto> Items { get; set; }
}

public class OrderItemDto
{
    public Guid ProductId { get; set; }
    public int Count { get; set; }
    public Money Price { get; set; }
}
