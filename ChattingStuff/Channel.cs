namespace Trichat.ChattingStuff;

public class Channel
{
    
    
    public ResponseCodes AddMessage(Message message)
    {
        if (message.EditHistory.Count == 0)
        {
            return ResponseCodes.Empty;
        }

        return ResponseCodes.Ok;
    }
}