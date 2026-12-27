using Trichat.Helpers;
using Trichat.Helpers.Trichat.ChattingStuff;

namespace Trichat.ChattingStuff;

public class Message(MessageRecord message)
{
    public readonly ConcurrentList<MessageRecord> EditHistory = [message];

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
        
        EditHistory.Add(message);
        return ResponseCodes.Ok;
    }
}