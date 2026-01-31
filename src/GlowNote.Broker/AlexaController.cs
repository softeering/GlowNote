using System.Text.Json;
using GlowNote.Broker.Models;
using Microsoft.AspNetCore.Mvc;
using MQTTnet;

namespace GlowNote.Broker;

[ApiController]
[Route("api/[controller]")]
public class AlexaController(ILogger<AlexaController> logger, IMqttClient brokerClient) : Controller
{
	[HttpPost("message")]
	public async Task<IActionResult> ProcessIntent(
		// [FromBody] AlexaMessageModel intent,
		HttpRequest request,
		CancellationToken cancellationToken
	)
	{
		var body = await new StreamReader(request.Body).ReadToEndAsync(cancellationToken);
		// TODO validate signature and certificate chain
		var alexaRequest = JsonSerializer.Deserialize<AlexaRequest>(body)!;

		if (string.IsNullOrWhiteSpace(alexaRequest.Recipient) || string.IsNullOrWhiteSpace(alexaRequest.Message))
		{
			return BadRequest(JsonSerializer.Serialize(new { }));
		}

		var targetPayload = new { Message = alexaRequest.Message };

		var message = new MqttApplicationMessageBuilder()
			.WithTopic($"glownote/kids/{alexaRequest.Recipient}/")
			.WithPayload(JsonSerializer.Serialize(targetPayload))
			.Build();
		await brokerClient.PublishAsync(message, cancellationToken);

		return Ok();
	}
}
