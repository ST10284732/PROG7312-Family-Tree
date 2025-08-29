namespace PROG7312_Family_Tree.Models
{
    public class PersonNodeViewModel
    {
        public string Name { get; set; }
        public List<PersonNodeViewModel> Children { get; set; } = new List<PersonNodeViewModel>();
    }
}
