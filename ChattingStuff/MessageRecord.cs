namespace Trichat.ChattingStuff;

public record MessageRecord(string Content, DateTime Timestamp, string Sender, byte[] SignedMessage)
{
    public long TimestampAsLong()
    {
        return ((DateTimeOffset)Timestamp).ToUnixTimeSeconds();
    }
}