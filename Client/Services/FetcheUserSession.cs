using Shared.Models.Admin;

namespace NYK_Blazor_Frontend.Services
{
    public class UserSession
    {
        public User? ActiveUser { get; private set; }
        public Guid? ActiveOrgId {get; set;}
        public event Action? Changed;

        public void Set(User? user)
        {
            ActiveUser = user;
            Changed?.Invoke();
        }
        public void SetOrgId(Guid? orgId)
        {
            ActiveOrgId = orgId;
            Changed?.Invoke();
        }
    }
}