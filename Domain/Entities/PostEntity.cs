namespace Domain.Entities
{
    public class PostEntity
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Content { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public Guid AuthorId { get; private set; }

        public UserEntity Author { get; private set; }
    }

}
