using System.Collections.Generic;

namespace APIs.DTOs
{
    [System.Serializable]
    public class GameDto
    {
        public int id;

        public int totalScore;

        public PlayerDto player;

        public List<GameProjectDto> gameProjects;
    }
}