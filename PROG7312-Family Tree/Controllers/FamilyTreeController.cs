using Microsoft.AspNetCore.Mvc;
using PROG7312_Family_Tree.Models;

namespace PROG7312_Family_Tree.Controllers
{
    public class FamilyTreeController : Controller
    {

        private PersonNodeViewModel BuildSampleTree()
        { 
            // Create your tree
            // 1. Parent of Family Tree
            var queen = new TreeNode<string> { Data = "Queen Elizabeth II" };

            // 2. Children of Queen Elizabeth II
            var charles = new TreeNode<string> { Data = "1. King Charles II", Parent = queen };
            var anne = new TreeNode<string> { Data = "2. Anne, Princess Royal", Parent = queen };
            var andrew = new TreeNode<string> { Data = "3. Andrew Duke of York", Parent = queen };
            var edward = new TreeNode<string> { Data = "4. Edward, Duke of Edinburgh", Parent = queen };

            // Add Children to Family Tree
            queen.Children.Add(charles);
            queen.Children.Add(anne);
            queen.Children.Add(andrew);
            queen.Children.Add(edward);

            // -------------------------------------------------------------------------------------------------------
            // 3. Children of King Charles II
            var william = new TreeNode<string> { Data = "1.1. William, Prince of Wales", Parent = charles };
            var harry = new TreeNode<string> { Data = "1.2. Harry, Duke of Sussex", Parent = charles };

            // Add Children to Family Tree
            charles.Children.Add(william);
            charles.Children.Add(harry);

            // 4. Children of William, Prince of Wales
            var george = new TreeNode<string> { Data = "1.1.1. Prince George of Wales", Parent = william };
            var charlotte = new TreeNode<string> { Data = "1.1.2. Princess Charlotte of Wales", Parent = william };
            var louis = new TreeNode<string> { Data = "1.1.3. Prince Louis of Wales", Parent = william };

            // Add Children to Family Tree
            william.Children.Add(george);
            william.Children.Add(charlotte);
            william.Children.Add(louis);

            // 4. Children of Harry, Duke of Sussex
            var archie = new TreeNode<string> { Data = "1.2.1. Prince Archie of Sussex", Parent = harry };
            var lilibet = new TreeNode<string> { Data = "1.2.2. Princess Lilibet of Sussex", Parent = harry };

            // Add Children to Family Tree
            harry.Children.Add(archie);
            harry.Children.Add(lilibet);

            // -------------------------------------------------------------------------------------------------------
            // 3. Children of Anne, Princess Royal
            var peter = new TreeNode<string> { Data = "2.1. Peter Phillips", Parent = anne };
            var zara = new TreeNode<string> { Data = "2.2. Zara Tindall", Parent = anne };

            // Add Children to Family Tree
            anne.Children.Add(peter);
            anne.Children.Add(zara);

            // 4. Children of Peter Phillips
            var savannah = new TreeNode<string> { Data = "2.1.1. Savannah", Parent = peter };
            var isla = new TreeNode<string> { Data = "2.1.2. Isla", Parent = peter };

            // Add Children to Family Tree
            peter.Children.Add(savannah);
            peter.Children.Add(isla);

            // 4. Children of Zara Tindall
            var mia = new TreeNode<string> { Data = "2.2.1. Mia", Parent = zara };
            var lena = new TreeNode<string> { Data = "2.2.2. Lena", Parent = zara };
            var lucas = new TreeNode<string> { Data = "2.2.3 Lucas", Parent = zara };

            // Add Children to Family Tree
            zara.Children.Add(mia);
            zara.Children.Add(lena);
            zara.Children.Add(lucas);

            // -------------------------------------------------------------------------------------------------------
            // 3. Children of Andrew Duke of York
            var beatrice = new TreeNode<string> { Data = "3.1. Princess Beatrice", Parent = andrew };
            var eugenie = new TreeNode<string> { Data = "3.2. Princess Eugenie", Parent = andrew };

            // Add Children to Family Tree
            andrew.Children.Add(beatrice);
            andrew.Children.Add(eugenie);

            // 4. Children of Princess Beatrice
            var sienna = new TreeNode<string> { Data = "3.1.1. Sienna", Parent = beatrice };
            var athena = new TreeNode<string> { Data = "3.1.2. Athena", Parent = beatrice };

            // Add Children to Family Tree
            beatrice.Children.Add(sienna);
            beatrice.Children.Add(athena);

            // 4. Children of Princess Eugenie
            var august = new TreeNode<string> { Data = "3.2.1. August", Parent = eugenie };
            var ernest = new TreeNode<string> { Data = "3.2.2. Ernest", Parent = eugenie };

            // Add Children to Family Tree
            eugenie.Children.Add(august);
            eugenie.Children.Add(ernest);

            // -------------------------------------------------------------------------------------------------------
            // 3. Children of Edward, Duke of Edinburgh
            var louise = new TreeNode<string> { Data = "4.1. Lady Louise Windsor", Parent = edward };
            var james = new TreeNode<string> { Data = "4.2. James, Earl of Wessex", Parent = edward };

            // Add Children to Family Tree
            edward.Children.Add(louise);
            edward.Children.Add(james);


            // Convert to ViewModel
            var viewModel = ConvertToViewModel(queen);

            return viewModel;
        }
        public IActionResult Index()
        {
            var root = BuildSampleTree();
            return View(root);
        }

        private PersonNodeViewModel ConvertToViewModel(TreeNode<string> node)
        {
            var vm = new PersonNodeViewModel { Name = node.Data };
            foreach (var child in node.Children)
            {
                vm.Children.Add(ConvertToViewModel(child));
            }
            return vm;
        }

        public IActionResult FamilyTreeBFS()
        {
            var root = BuildSampleTree();
            var levels = GetBFSLevels(root);
            return View(levels); 
        }

        public IActionResult FamilyTreeDFS()
        {
            var root = BuildSampleTree(); 
            return View(root); 
        }



        private List<string> GetBFS(PersonNodeViewModel root)
        {
            var result = new List<string>();
            var queue = new Queue<PersonNodeViewModel>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                result.Add(node.Name);
                foreach (var child in node.Children)
                    queue.Enqueue(child);
            }

            return result;
        }

        private List<string> GetDFS(PersonNodeViewModel root)
        {
            var result = new List<string>();
            var stack = new Stack<PersonNodeViewModel>();
            stack.Push(root);

            while (stack.Count > 0)
            {
                var node = stack.Pop();
                result.Add(node.Name);
                // Push children in reverse to maintain left-to-right order
                for (int i = node.Children.Count - 1; i >= 0; i--)
                    stack.Push(node.Children[i]);
            }

            return result;
        }

        private List<List<string>> GetBFSLevels(PersonNodeViewModel root)
        {
            var result = new List<List<string>>();
            if (root == null) return result;

            var queue = new Queue<PersonNodeViewModel>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                int levelCount = queue.Count;
                var currentLevel = new List<string>();

                for (int i = 0; i < levelCount; i++)
                {
                    var node = queue.Dequeue();
                    currentLevel.Add(node.Name);

                    foreach (var child in node.Children)
                        queue.Enqueue(child);
                }

                result.Add(currentLevel); // add this level
            }

            return result;
        }

        private List<List<string>> GetDFSLevels(PersonNodeViewModel root)
        {
            var result = new List<List<string>>();
            FillDFSLevels(root, 0, result);
            return result;
        }

        private void FillDFSLevels(PersonNodeViewModel node, int depth, List<List<string>> result)
        {
            if (node == null) return;

            if (result.Count <= depth)
                result.Add(new List<string>());

            result[depth].Add(node.Name);

            foreach (var child in node.Children)
                FillDFSLevels(child, depth + 1, result);
        }


    }
}

