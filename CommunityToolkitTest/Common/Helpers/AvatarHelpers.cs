namespace CommunityToolkitTest.Common.Helpers;

public static class AvatarHelpers
{
    public static string GetInitials(string username)
    {
        var initials = "";
        var words = username.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        switch (words.Length)
        {
            case 1:
            {
                initials = words[0][0].ToString();
                break;
            }
            case > 1:
            {
                var initialsString = words[0][0].ToString() + words[^1][0];
                initials = initialsString;
                break;
            }
        }

        return initials.ToUpper();
    }
}