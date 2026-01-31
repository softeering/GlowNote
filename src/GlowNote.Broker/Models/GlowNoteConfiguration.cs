namespace GlowNote.Broker.Models;

public record GlowNoteConfiguration(MqttBroker MqttBroker);

public record MqttBroker(string Host, int Port, string ClientId, string Username, string Password);
