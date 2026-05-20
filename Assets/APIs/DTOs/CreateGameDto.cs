using System;
using System.Collections.Generic;

namespace APIs.DTOs
{
    [Serializable]
    public class CreateGameDto
    {
        public List<GameProjectDto> projects;
    }
}