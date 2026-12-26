namespace CIS3285_Unit3Sample_2024.Models
{
    public class MessageRecord
    {
        public MessageRecord(int roomID, string authorName, string text)
        {
            // Changes Sprint 1 -- User Story 1B -- Kobe Casey
            // Changes Sprint 1 -- I want to create rooms for categorizing conversations -- Mussie
            RoomID = roomID;
            Text = text;
            AuthorName = authorName;
        }

        public int RoomID
        {
            get;
            private set;
        }

        public string Text
        {
            // Changes Sprint 1 -- I want to create rooms for categorizing conversations -- Mussie
            get;
            private set;
        }

        public string AuthorName
        {
            // Changes Sprint 1 -- User Story 1B -- Kobe Casey
            get;
            private set;
        }
    }
}
