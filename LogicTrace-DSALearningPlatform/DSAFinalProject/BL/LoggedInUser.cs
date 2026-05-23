using DSAFinalProject.BL;
using DSAFinalProject.DL;

public static class LoggedInUser
{
    public static User CurrentUser { get; set; }
    public static bool IsLoggedIn => CurrentUser != null;
    public static string UserType => CurrentUser?.UserType ?? "guest";

    public static string Username => CurrentUser?.Username ?? string.Empty;
    public static string Email => CurrentUser?.Email ?? string.Empty;
    public static int UserID => CurrentUser?.UserID ?? 0;

    public static void Login(User user)
    {
        CurrentUser = user;
    }

    public static void RefreshUserData()
    {
        if (CurrentUser != null)
        {
            var userCRUD = new UserCRUD();
            var updatedUser = userCRUD.GetUserById(CurrentUser.UserID);
            if (updatedUser != null)
            {
                CurrentUser = updatedUser;
            }
        }
    }
}
