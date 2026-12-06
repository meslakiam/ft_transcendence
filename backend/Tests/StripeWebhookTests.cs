using System.Security.Cryptography;
using System.Text;
using API.Controllers;
using Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Tests;

public class StripeWebhookTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task WebhookProcessesOnlyValidSignatures(bool validSignature)
    {
        const string secret = "whsec_disposable_test_secret";
        const string payload = "{\"id\":\"evt_test\",\"type\":\"payment_intent.succeeded\",\"data\":{\"object\":{\"object\":\"payment_intent\",\"id\":\"pi_test\"}}}";
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var key = Encoding.UTF8.GetBytes(validSignature ? secret : "incorrect_secret");
        var signature = Convert.ToHexString(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes($"{timestamp}.{payload}"))).ToLowerInvariant();
        var payments = new Mock<IOrderPaymentService>();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Stripe:WebhookSecret"] = secret
        }).Build();
        var controller = new StripeWebhooksController(config, payments.Object, NullLogger<StripeWebhooksController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        controller.Request.Headers["Stripe-Signature"] = $"t={timestamp},v1={signature}";
        controller.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(payload));

        var response = await controller.Receive(CancellationToken.None);

        if (validSignature)
            Assert.IsType<OkResult>(response);
        else
            Assert.IsType<BadRequestObjectResult>(response);
        payments.Verify(p => p.HandleVerifiedEventAsync("evt_test", "payment_intent.succeeded", "pi_test",
            It.IsAny<CancellationToken>()), validSignature ? Times.Once : Times.Never);
    }
}
