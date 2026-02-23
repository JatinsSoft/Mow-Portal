using Microsoft.AspNetCore.Components.Server.Circuits;

namespace MealsOnWheels.SPA.Handlers
{
    public class GlobalCircuitHandler : CircuitHandler
    {
        private readonly ILogger<GlobalCircuitHandler> _logger;

        public GlobalCircuitHandler(ILogger<GlobalCircuitHandler> logger)
        {
            _logger = logger;
        }

        public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            string message = $"Circuit opened: {circuit.Id}";
            _logger.LogInformation(message);
            return Task.CompletedTask;
        }

        public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            string message = $"Circuit {circuit.Id} disconnected due to connection down.";
            _logger.LogError(message);
            return Task.CompletedTask;
        }

        public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            string message = $"Circuit closed: {circuit.Id}";
            _logger.LogInformation(message);
            return Task.CompletedTask;
        }
    }
}