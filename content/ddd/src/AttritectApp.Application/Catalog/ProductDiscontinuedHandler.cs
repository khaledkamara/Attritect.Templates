using Attritect.Abstractions;
using AttritectApp.Domain.Catalog;
using Microsoft.Extensions.Logging;

namespace AttritectApp.Application.Catalog;

/// <summary>
/// Reacts to a domain event after the save commits (found automatically). Put follow-up work here: notify
/// purchasing, update a read model, send a message.
/// </summary>
public partial class ProductDiscontinuedHandler(ILogger<ProductDiscontinuedHandler> logger) : ICrudEventHandler<ProductDiscontinued>
{
    public Task HandleAsync(ProductDiscontinued domainEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        LogDiscontinued(logger, domainEvent.ProductId, domainEvent.Name);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Product {ProductId} ({Name}) was discontinued.")]
    private static partial void LogDiscontinued(ILogger logger, int productId, string name);
}
