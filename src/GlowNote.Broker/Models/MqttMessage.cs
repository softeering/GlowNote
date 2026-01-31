namespace GlowNote.Broker.Models;

public class MqttMessage(string Type, string Text, string? Sound, int Priority = 0);
