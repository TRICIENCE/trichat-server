namespace Trichat.ChattingStuff;

public class Message(MessageRecord message)
{
    private readonly List<MessageRecord> _editHistory = [message];
    public IReadOnlyList<MessageRecord> EditHistory => _editHistory.AsReadOnly();

    public MessageRecord? GetMostRecent()
    {
        if (EditHistory.Count != 0)
        {
            return EditHistory.Last();
        }

        return null;
    }

    public ResponseCodes Edit(MessageRecord message)
    {
        var timestamp = ((DateTimeOffset)message.Timestamp).ToUnixTimeSeconds();

        var historyTimestamps = new List<long> {};
        foreach (var messageInstance in EditHistory)
        {
            historyTimestamps.Add(messageInstance.TimestampAsLong());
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