using System.Text.Json;
using GlowNote.Broker.Models;
using Microsoft.AspNetCore.Mvc;
using MQTTnet;

namespace GlowNote.Broker;

[ApiController]
[Route("api/[controller]")]
public class MessageController(ILogger<MessageController> logger, IMqttClient brokerClient) : Controller
{
	[HttpPost]
	public async Task<IActionResult> ProcessIntent([FromBody] MessageModel inputMessage, CancellationToken cancellationToken)
	{
		if (!ModelState.IsValid)
		{
			return BadRequest(ModelState);
		}

		var targetPayload = new { Sender = inputMessage.Sender, Message = inputMessage.Message };

		var message = new MqttApplicationMessageBuilder()
			.WithTopic($"glownote/kids/{inputMessage.Recipient}/")
			.WithPayload(JsonSerializer.Serialize(targetPayload))
			.Build();
		await brokerClient.PublishAsync(message, cancellationToken);

		return Ok();
	}
}
