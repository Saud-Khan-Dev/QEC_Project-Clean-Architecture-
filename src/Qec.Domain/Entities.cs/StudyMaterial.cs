namespace Qec.Domain.Entities.cs;

public class StudyMaterial
{
    public StudyMaterial(string topicName, string materialLink, string description)
    {
        if (string.IsNullOrEmpty(topicName) || string.IsNullOrEmpty(materialLink) || string.IsNullOrEmpty(description))
        {
            throw new ArgumentException("Please Provide the Valid Parameters");
        }
        TopicName = topicName;
        MaterialLink = materialLink;
        Description = description;
    }
    public int Id { get; set; }
    public string TopicName { get; private set; }
    public string MaterialLink { get; private set; }
    public string Description { get; private set; }
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    public DateTime UpdatedAt = DateTime.Now;


    public void Update(string topicName, string materialLink, string description)
    {
        if (string.IsNullOrEmpty(topicName) || string.IsNullOrEmpty(materialLink) || string.IsNullOrEmpty(description))
        {
            throw new ArgumentException("Please Provide the Valid Parameters");
        }
        TopicName = topicName;
        MaterialLink = materialLink;
        Description = description;
    }

}