using System.ComponentModel.DataAnnotations;
namespace GymApp.ViewModels.Memberships
{
    public class MemberSelectListViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
    }
}
