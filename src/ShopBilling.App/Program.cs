using ShopBilling.Core;

BillingService service = new BillingService();

void PrintBill(int number, List<CartItem> items, string? coupon)
{
    decimal subtotal = service.GetSubtotal(items);
    decimal discount = service.GetDiscount(subtotal, coupon);
    decimal total = service.GetTotal(subtotal, discount);

    Console.WriteLine(
        $"Bill {number}: {subtotal:F2} | {discount:F2} | {total:F2}");
}

PrintBill(1, new List<CartItem>
{
    new CartItem("Shirt", 400, 2),
    new CartItem("Shoes", 800, 1)
}, null);

PrintBill(2, new List<CartItem>
{
    new CartItem("Pen", 50, 10),
    new CartItem("Bag", 500, 1)
}, "SAVE10");

PrintBill(3, new List<CartItem>
{
    new CartItem("Notebook", 50, 1)
}, null);