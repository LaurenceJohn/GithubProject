namespace GithubAPI.Models.DTO
{
    public class GithubRepoDTO
    {
        public long Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Full_Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string Html_Url { get; set; } = string.Empty;

        public string? Language { get; set; }

        public bool Private { get; set; }

        public DateTime Created_At { get; set; }

        public DateTime Updated_At { get; set; }
    }
}
