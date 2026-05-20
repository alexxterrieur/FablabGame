using System;

namespace APIs.DTOs
{
    [Serializable]
    public class AssignPlayerDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string SecondName { get; set; } = string.Empty;
        
        public int GameId { get; set; }
    }
}