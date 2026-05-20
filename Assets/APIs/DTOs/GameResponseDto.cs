using System;

namespace APIs.DTOs
{
    [Serializable]
    public class GameResponseDto
    {
        public int gameId { get; set; }
        public int totalScore { get; set; }
    }
}