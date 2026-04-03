using System;
using System.Collections.Generic;
using System.Threading.Tasks;
#region Services (Simulating external services with different signatures)
public class OrderService
{
    public async Task<Guid> CreateOrderAsync(decimal amount)
    {
        await Task.Delay(200);
        var orderId = Guid.NewGuid();
        Console.WriteLine($"[Order] Created Order: {orderId}, Amount: {amount}");
        return orderId;
    }
    public async Task CancelOrderAsync(Guid orderId)
    {
        await Task.Delay(100);
        Console.WriteLine($"[Order] Cancelled Order: {orderId}");
    }
}
public class InventoryService
{
    public async Task ReserveAsync(string[] items)
    {
        await Task.Delay(200);
        Console.WriteLine($"[Inventory] Reserved: {string.Join(",", items)}");
    }
    public async Task ReleaseAsync(string[] items)
    {
        await Task.Delay(100);
        Console.WriteLine($"[Inventory] Released: {string.Join(",", items)}");
    }
}
public class PaymentService
{
    public async Task<Guid> PayAsync(Guid orderId, decimal amount)
    {
        await Task.Delay(200);
        Console.WriteLine($"[Payment] Processing payment for Order: {orderId}");
        // Simulate failure
        throw new Exception("Payment failed!");
        // return Guid.NewGuid();
    }
    public async Task RefundAsync(Guid paymentId)
    {
        await Task.Delay(100);
        Console.WriteLine($"[Payment] Refunded Payment: {paymentId}");
    }
}
#endregion
#region Saga Infrastructure
public class SagaStep
{
    public Func<Task> Execute { get; set; }
    public Func<Task> Compensate { get; set; }
}
public class SagaOrchestrator
{
    private readonly List<SagaStep> _steps = new();
    public void AddStep(Func<Task> execute, Func<Task> compensate)
    {
        _steps.Add(new SagaStep
        {
            Execute = execute,
            Compensate = compensate
        });
    }
    public async Task ExecuteAsync()
    {
        var completedSteps = new Stack<SagaStep>();
        try
        {
            foreach (var step in _steps)
            {
                await step.Execute();      // 👉 forward action
                completedSteps.Push(step); // track success
            }

            Console.WriteLine("\n✅ Saga completed successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Error: {ex.Message}");
            Console.WriteLine("🔁 Starting compensation...\n");

            while (completedSteps.Count > 0)
            {
                var step = completedSteps.Pop();
                await step.Compensate(); // 👉 rollback
            }
        }
    }
}
#endregion
#region Program
class Program
{
    static async Task Main(string[] args)
    {
        var orderService = new OrderService();
        var inventoryService = new InventoryService();
        var paymentService = new PaymentService();

        var saga = new SagaOrchestrator();

        // Local state (no shared context class)
        Guid orderId = Guid.Empty;
        Guid paymentId = Guid.Empty;

        decimal amount = 500;
        var items = new[] { "Item1", "Item2" };

        // 🧾 Step 1: Create Order
        saga.AddStep(
            async () =>
            {
                orderId = await orderService.CreateOrderAsync(amount);
            },
            async () =>
            {
                await orderService.CancelOrderAsync(orderId);
            }
        );

        // 📦 Step 2: Reserve Inventory
        saga.AddStep(
            async () =>
            {
                await inventoryService.ReserveAsync(items);
            },
            async () =>
            {
                await inventoryService.ReleaseAsync(items);
            }
        );

        // 💳 Step 3: Process Payment (will fail)
        saga.AddStep(
            async () =>
            {
                paymentId = await paymentService.PayAsync(orderId, amount);
            },
            async () =>
            {
                await paymentService.RefundAsync(paymentId);
            }
        );

        await saga.ExecuteAsync();
    }
}

#endregion