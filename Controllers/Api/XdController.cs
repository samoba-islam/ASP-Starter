using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class XdController : ControllerBase
{
    [HttpGet("love")]
    public object GetLove()
    {
        return new[]
        {
            new
            {
                Name = "Love",
                Description = "A strong feeling of affection and care towards someone or something."
            },
            new
            {
                Name = "Happiness",
                Description = "A state of well-being and contentment, often characterized by feelings of joy and satisfaction."
            },
            new
            {
                Name = "Friendship",
                Description = "A close and trusting relationship between two or more people, based on mutual affection and support."
            }
        };
    }


    [HttpGet("sadness")]
    public object GetSadness()
    {
        return new[]
        {
            new
            {
                Name = "Sadness",
                Description = "A feeling of sorrow, unhappiness, or grief, often caused by loss, disappointment, or difficult circumstances."
            },
            new
            {
                Name = "Loneliness",
                Description = "A state of being alone or feeling isolated from others, which can lead to feelings of sadness and longing for companionship."
            },
            new
            {
                Name = "Heartbreak",
                Description = "The intense emotional pain and distress experienced after the loss of a loved one or the end of a significant relationship."
            }
        };
    }
}
