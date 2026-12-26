namespace Trichat.ChattingStuff;

public class Message(MessageInstance message)
{
    private readonly List<MessageInstance> _editHistory = [message];
    public IReadOnlyList<MessageInstance> EditHistory => _editHistory.AsReadOnly();

    public MessageInstance? GetMostRecent()
    {
        if (EditHistory.Count != 0)
        {
            return EditHistory.Last();
        }

        return null;
    }

    public ResponseCodes Edit(MessageInstance message)
    {
        var timestamp = ((DateTimeOffset)message.Timestamp).ToUnixTimeSeconds();

        var historyTimestamps = new List<long> {};
        foreach (var messageInstance in EditHistory)
        {
            historyTimestamps.Add(((DateTimeOffset)messageInstance.Timestamp).ToUnixTimeSeconds());
        }

        foreach (var historicalTimestamp in historyTimestamps)
        {
            if (timestamp < historicalTimestamp)
            {
                Console.Error.WriteLine("ERROR: NEW EDIT CANNOT HAVE TAKEN PLACE BEFORE PREVIOUS EDITS");
                return ResponseCodes.AdditionHappenedBeforePreviousHistory;
            }
        }
        
        _editHistory.Add(message);
        return ResponseCodes.Ok;
    }
}