namespace Trichat.ChattingStuff;

public class MessageInstance(string messageContent, DateTime timeSent, string sentFrom, byte[] signedHash)
 {
     public readonly string Content = messageContent;
     public readonly DateTime Timestamp = timeSent;
     public readonly string Sender = sentFrom;
     public readonly byte[] SignedMessage = signedHash;
 }