using System;
using System.Threading.Tasks;

var serializer = new X12Serializer();
var transport = new MockTransport();

var exchange = new EdiExchangeService(serializer, transport);

await exchange.SendPurchaseOrderAsync(
    new PurchaseOrder
    {
        OrderNumber = "PO123456",
        CustomerId = "ABC123",
        Total = 1520.75m
    },
    "TradingPartnerA");

public class PurchaseOrder
{
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public interface IEdiSerializer
{
    string Serialize(PurchaseOrder order);
    PurchaseOrder Deserialize(string ediMessage);
}

public interface IEdiTransport
{
    Task SendAsync(string destination, string ediMessage);
    Task<string> ReceiveAckAsync();
}

public class EdiExchangeService
{
    private readonly IEdiSerializer _serializer;
    private readonly IEdiTransport _transport;

    public EdiExchangeService(
        IEdiSerializer serializer,
        IEdiTransport transport)
    {
        _serializer = serializer;
        _transport = transport;
    }

    public async Task SendPurchaseOrderAsync(
        PurchaseOrder order,
        string partner)
    {
        Console.WriteLine($"Generating EDI for PO {order.OrderNumber}");

        string edi = _serializer.Serialize(order);

        Console.WriteLine("Sending EDI...");
        await _transport.SendAsync(partner, edi);

        Console.WriteLine("Waiting for acknowledgment...");
        string ack = await _transport.ReceiveAckAsync();

        if (ack.Contains("AK5*A"))
        {
            Console.WriteLine("Partner accepted the transaction.");
            // Update database status = Sent
        }
        else
        {
            Console.WriteLine("Partner rejected the transaction.");
            // Log failure
            // Retry or alert
        }
    }
}

public class X12Serializer : IEdiSerializer
{
    public string Serialize(PurchaseOrder order)
    {
        return $"""
ISA*00*          *00*          *ZZ*SENDER*ZZ*RECEIVER*
ST*850*0001
BEG*00*NE*{order.OrderNumber}
N1*BY*{order.CustomerId}
CTT*1
SE*5*0001
""";
    }

    public PurchaseOrder Deserialize(string ediMessage)
    {
        // Normally use an EDI parser here.
        return new PurchaseOrder();
    }
}

public class MockTransport : IEdiTransport
{
    public Task SendAsync(string destination, string ediMessage)
    {
        Console.WriteLine($"Sending to {destination}");
        Console.WriteLine(ediMessage);

        return Task.CompletedTask;
    }

    public async Task<string> ReceiveAckAsync()
    {
        await Task.Delay(1000);

        return """
ST*997*0001
AK1*PO
AK5*A
AK9*A
SE*5*0001
""";
    }
}


