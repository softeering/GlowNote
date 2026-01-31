namespace GlowNote.Broker.Models;

public record AlexaRequest(Request Request)
{
	public string? Recipient => this.Request.Intent.Slots.GetValueOrDefault("Recipient", null)?.Value;
	public string? Message => this.Request.Intent.Slots.GetValueOrDefault("Message", null)?.Value;
}

public record Request(string Type, Intent Intent)
{
}

public record Intent(string Name, Dictionary<string, Slot> Slots)
{
}

public record Slot(string Name, string Value, object SlotValue)
{
}
