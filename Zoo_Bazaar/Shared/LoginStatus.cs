namespace Shared
{
    public enum LoginStatus
    {
        Success,
        UserNotFound,
        InvalidPassword,
        NotAdmin,
        NotCaretaker,
        NotTicketEmployee,
        NotUser,
        DatabaseError
    }
}
