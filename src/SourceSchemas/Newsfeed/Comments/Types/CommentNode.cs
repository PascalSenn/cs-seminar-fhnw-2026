namespace CsSeminar.Newsfeed.Comments.Types;

[ObjectType<Comment>]
public static partial class CommentNode
{
    [BindMember(nameof(Comment.AuthorId))]
    public static User GetAuthor([Parent] Comment comment) => new(comment.AuthorId);
}
